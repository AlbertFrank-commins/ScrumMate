using MediatR;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Backlog;

/// <summary>Lista las épicas del proyecto. Rol: miembro.</summary>
public sealed record ListarEpicasQuery(Guid ProyectoId) : IRequest<IReadOnlyList<EpicaDto>>;

public sealed class ListarEpicasHandler : IRequestHandler<ListarEpicasQuery, IReadOnlyList<EpicaDto>>
{
    private readonly IEpicaRepository _epicas;
    private readonly IAutorizacionProyecto _autorizacion;

    public ListarEpicasHandler(IEpicaRepository epicas, IAutorizacionProyecto autorizacion)
    {
        _epicas = epicas;
        _autorizacion = autorizacion;
    }

    public async Task<IReadOnlyList<EpicaDto>> Handle(ListarEpicasQuery request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirMiembroAsync(request.ProyectoId, cancellationToken);
        var epicas = await _epicas.ListarPorProyectoAsync(request.ProyectoId, cancellationToken);
        return epicas.Select(e => e.ADto()).ToList();
    }
}
