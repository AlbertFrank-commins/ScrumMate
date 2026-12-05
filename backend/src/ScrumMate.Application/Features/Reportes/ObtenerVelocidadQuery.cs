using MediatR;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Reportes;

/// <summary>Puntos comprometidos y completados de cada sprint cerrado, del más antiguo al más reciente. Rol: miembro.</summary>
public sealed record ObtenerVelocidadQuery(Guid ProyectoId) : IRequest<IReadOnlyList<VelocidadDto>>;

public sealed class ObtenerVelocidadHandler : IRequestHandler<ObtenerVelocidadQuery, IReadOnlyList<VelocidadDto>>
{
    private readonly ISprintRepository _sprints;
    private readonly IAutorizacionProyecto _autorizacion;

    public ObtenerVelocidadHandler(ISprintRepository sprints, IAutorizacionProyecto autorizacion)
    {
        _sprints = sprints;
        _autorizacion = autorizacion;
    }

    public async Task<IReadOnlyList<VelocidadDto>> Handle(ObtenerVelocidadQuery request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirMiembroAsync(request.ProyectoId, cancellationToken);

        var sprints = await _sprints.ListarPorProyectoAsync(request.ProyectoId, cancellationToken);
        return sprints
            .Where(s => s.Estado == EstadoSprint.Cerrado)
            .Select(s => new VelocidadDto(s.Id, s.Nombre, s.PuntosComprometidos(), s.PuntosCompletados()))
            .ToList();
    }
}
