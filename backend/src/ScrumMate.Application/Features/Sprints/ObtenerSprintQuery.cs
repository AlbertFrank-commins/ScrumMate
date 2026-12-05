using MediatR;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Sprints;

/// <summary>Detalle de un sprint con sus puntos. Rol: miembro.</summary>
public sealed record ObtenerSprintQuery(Guid SprintId) : IRequest<SprintDto>;

public sealed class ObtenerSprintHandler : IRequestHandler<ObtenerSprintQuery, SprintDto>
{
    private readonly ISprintRepository _sprints;
    private readonly IAutorizacionProyecto _autorizacion;

    public ObtenerSprintHandler(ISprintRepository sprints, IAutorizacionProyecto autorizacion)
    {
        _sprints = sprints;
        _autorizacion = autorizacion;
    }

    public async Task<SprintDto> Handle(ObtenerSprintQuery request, CancellationToken cancellationToken)
    {
        var sprint = await SprintsComun.ObtenerSprintAsync(_sprints, request.SprintId, conHistorias: true, cancellationToken);
        await _autorizacion.ExigirMiembroAsync(sprint.ProyectoId, cancellationToken);
        return sprint.ADto();
    }
}
