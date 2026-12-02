using MediatR;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Sprints;

/// <summary>Sprints del proyecto, del más antiguo al más reciente. Rol: miembro.</summary>
public sealed record ListarSprintsQuery(Guid ProyectoId) : IRequest<IReadOnlyList<SprintDto>>;

public sealed class ListarSprintsHandler : IRequestHandler<ListarSprintsQuery, IReadOnlyList<SprintDto>>
{
    private readonly ISprintRepository _sprints;
    private readonly IAutorizacionProyecto _autorizacion;

    public ListarSprintsHandler(ISprintRepository sprints, IAutorizacionProyecto autorizacion)
    {
        _sprints = sprints;
        _autorizacion = autorizacion;
    }

    public async Task<IReadOnlyList<SprintDto>> Handle(ListarSprintsQuery request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirMiembroAsync(request.ProyectoId, cancellationToken);

        var sprints = await _sprints.ListarPorProyectoAsync(request.ProyectoId, cancellationToken);
        return sprints.Select(s => s.ADto()).ToList();
    }
}
