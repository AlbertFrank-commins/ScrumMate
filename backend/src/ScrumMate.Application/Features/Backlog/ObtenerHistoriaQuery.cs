using MediatR;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Backlog;

/// <summary>Detalle de una historia con sus criterios. Rol: miembro.</summary>
public sealed record ObtenerHistoriaQuery(Guid HistoriaId) : IRequest<HistoriaDetalleDto>;

public sealed class ObtenerHistoriaHandler : IRequestHandler<ObtenerHistoriaQuery, HistoriaDetalleDto>
{
    private readonly IHistoriaRepository _historias;
    private readonly IAutorizacionProyecto _autorizacion;

    public ObtenerHistoriaHandler(IHistoriaRepository historias, IAutorizacionProyecto autorizacion)
    {
        _historias = historias;
        _autorizacion = autorizacion;
    }

    public async Task<HistoriaDetalleDto> Handle(ObtenerHistoriaQuery request, CancellationToken cancellationToken)
    {
        var historia = await BacklogComun.ObtenerHistoriaAsync(_historias, request.HistoriaId, conCriterios: true, cancellationToken);
        await _autorizacion.ExigirMiembroAsync(historia.ProyectoId, cancellationToken);
        return historia.ADetalle();
    }
}
