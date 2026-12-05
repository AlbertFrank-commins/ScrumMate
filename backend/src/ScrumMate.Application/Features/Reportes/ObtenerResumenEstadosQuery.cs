using MediatR;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Reportes;

/// <summary>Cantidad de historias del proyecto por estado (backlog y sprints). Rol: miembro.</summary>
public sealed record ObtenerResumenEstadosQuery(Guid ProyectoId) : IRequest<ResumenEstadosDto>;

public sealed class ObtenerResumenEstadosHandler : IRequestHandler<ObtenerResumenEstadosQuery, ResumenEstadosDto>
{
    private readonly IHistoriaRepository _historias;
    private readonly IAutorizacionProyecto _autorizacion;

    public ObtenerResumenEstadosHandler(IHistoriaRepository historias, IAutorizacionProyecto autorizacion)
    {
        _historias = historias;
        _autorizacion = autorizacion;
    }

    public async Task<ResumenEstadosDto> Handle(ObtenerResumenEstadosQuery request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirMiembroAsync(request.ProyectoId, cancellationToken);

        var conteo = await _historias.ContarPorEstadoAsync(request.ProyectoId, cancellationToken);
        int Contar(EstadoHistoria estado) => conteo.TryGetValue(estado, out var n) ? n : 0;

        return new ResumenEstadosDto(
            Contar(EstadoHistoria.PorHacer),
            Contar(EstadoHistoria.EnProgreso),
            Contar(EstadoHistoria.EnRevision),
            Contar(EstadoHistoria.Hecho));
    }
}
