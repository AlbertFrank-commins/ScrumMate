using MediatR;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Backlog;

/// <summary>
/// Todas las historias del proyecto ordenadas por OrdenBacklog (las de un sprint traen su SprintId).
/// Rol: miembro.
/// </summary>
public sealed record ObtenerBacklogQuery(Guid ProyectoId) : IRequest<IReadOnlyList<HistoriaDto>>;

public sealed class ObtenerBacklogHandler : IRequestHandler<ObtenerBacklogQuery, IReadOnlyList<HistoriaDto>>
{
    private readonly IHistoriaRepository _historias;
    private readonly IAutorizacionProyecto _autorizacion;

    public ObtenerBacklogHandler(IHistoriaRepository historias, IAutorizacionProyecto autorizacion)
    {
        _historias = historias;
        _autorizacion = autorizacion;
    }

    public async Task<IReadOnlyList<HistoriaDto>> Handle(ObtenerBacklogQuery request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirMiembroAsync(request.ProyectoId, cancellationToken);
        var historias = await _historias.ListarBacklogAsync(request.ProyectoId, cancellationToken);
        return historias.Select(h => h.ADto()).ToList();
    }
}
