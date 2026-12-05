using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Kanban;

/// <summary>Tablero del sprint: siempre 4 columnas (PorHacer, EnProgreso, EnRevision, Hecho). Rol: miembro.</summary>
public sealed record ObtenerTableroQuery(Guid SprintId) : IRequest<TableroDto>;

public sealed class ObtenerTableroHandler : IRequestHandler<ObtenerTableroQuery, TableroDto>
{
    private readonly ISprintRepository _sprints;
    private readonly IHistoriaRepository _historias;
    private readonly IAutorizacionProyecto _autorizacion;

    public ObtenerTableroHandler(ISprintRepository sprints, IHistoriaRepository historias, IAutorizacionProyecto autorizacion)
    {
        _sprints = sprints;
        _historias = historias;
        _autorizacion = autorizacion;
    }

    public async Task<TableroDto> Handle(ObtenerTableroQuery request, CancellationToken cancellationToken)
    {
        var sprint = await _sprints.ObtenerPorIdAsync(request.SprintId, cancellationToken)
            ?? throw new NoEncontradoException("Sprint", request.SprintId);
        await _autorizacion.ExigirMiembroAsync(sprint.ProyectoId, cancellationToken);

        var historias = await _historias.ListarPorSprintAsync(sprint.Id, cancellationToken);

        var columnas = Enum.GetValues<EstadoHistoria>()
            .Select(estado =>
            {
                var enColumna = historias.Where(h => h.Estado == estado).OrderBy(h => h.OrdenBacklog).ToList();
                return new ColumnaDto(estado, enColumna.Sum(h => h.Puntos ?? 0), enColumna.Select(h => h.ADto()).ToList());
            })
            .ToList();

        return new TableroDto(sprint.Id, columnas);
    }
}
