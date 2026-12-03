using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Reportes;

/// <summary>
/// Puntos restantes por día contra la línea ideal. Rol: miembro.
/// Los días se cuentan en UTC, igual que historial_estados.
/// </summary>
public sealed record ObtenerBurndownQuery(Guid SprintId) : IRequest<BurndownDto>;

public sealed class ObtenerBurndownHandler : IRequestHandler<ObtenerBurndownQuery, BurndownDto>
{
    private readonly ISprintRepository _sprints;
    private readonly IHistorialEstadoRepository _historial;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly TimeProvider _reloj;

    public ObtenerBurndownHandler(ISprintRepository sprints, IHistorialEstadoRepository historial, IAutorizacionProyecto autorizacion, TimeProvider reloj)
    {
        _sprints = sprints;
        _historial = historial;
        _autorizacion = autorizacion;
        _reloj = reloj;
    }

    public async Task<BurndownDto> Handle(ObtenerBurndownQuery request, CancellationToken cancellationToken)
    {
        var sprint = await _sprints.ObtenerConHistoriasAsync(request.SprintId, cancellationToken)
            ?? throw new NoEncontradoException("Sprint", request.SprintId);
        await _autorizacion.ExigirMiembroAsync(sprint.ProyectoId, cancellationToken);

        var historial = await _historial.ListarPorSprintAsync(sprint.Id, cancellationToken);
        var hoy = DateOnly.FromDateTime(_reloj.GetUtcNow().UtcDateTime);

        return Burndown.Calcular(sprint, historial, hoy);
    }
}

/// <summary>Cálculo puro del burndown, separado del handler para probarlo sin base de datos.</summary>
public static class Burndown
{
    /// <summary>
    /// Total = puntos comprometidos del sprint (al cierre, si está cerrado).
    /// Restantes de un día = total − puntos de las historias que al final de ese día estaban en Hecho.
    /// Una historia reabierta vuelve a sumar. En un sprint planificado, o en días futuros, los restantes son null.
    /// El último día refleja el estado final, aunque el sprint se haya cerrado después de su fecha de fin.
    /// </summary>
    public static BurndownDto Calcular(Sprint sprint, IReadOnlyList<HistorialEstado> historial, DateOnly hoy)
    {
        var total = sprint.PuntosComprometidos();
        var puntosPorHistoria = sprint.Historias.ToDictionary(h => h.Id, h => h.Puntos ?? 0);
        var cambiosPorHistoria = historial
            .Where(h => puntosPorHistoria.ContainsKey(h.HistoriaId))
            .GroupBy(h => h.HistoriaId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Fecha).ToList());

        var dias = sprint.FechaFin.DayNumber - sprint.FechaInicio.DayNumber;
        var puntos = new List<PuntoBurndownDto>(dias + 1);

        for (var i = 0; i <= dias; i++)
        {
            var fecha = sprint.FechaInicio.AddDays(i);
            var ideal = Math.Round(total - (decimal)total * i / dias, 2);

            int? restantes = null;
            var conDatos = sprint.Estado == EstadoSprint.Cerrado || (sprint.Estado == EstadoSprint.Activo && fecha <= hoy);
            if (conDatos)
            {
                // El último día incluye también lo terminado después de la fecha de fin (sprint cerrado tarde).
                var finDelDia = i == dias ? DateTime.MaxValue : fecha.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                var hechos = puntosPorHistoria
                    .Where(p => EstabaHecha(cambiosPorHistoria.GetValueOrDefault(p.Key), finDelDia))
                    .Sum(p => p.Value);
                restantes = Math.Max(total - hechos, 0);
            }

            puntos.Add(new PuntoBurndownDto(fecha, restantes, ideal));
        }

        return new BurndownDto(sprint.Id, sprint.Estado, total, puntos);
    }

    private static bool EstabaHecha(List<HistorialEstado>? cambios, DateTime antesDe)
    {
        var ultimo = cambios?.LastOrDefault(c => c.Fecha < antesDe);
        return ultimo?.EstadoNuevo == EstadoHistoria.Hecho;
    }
}
