using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Proyectos;

/// <summary>Detalle de un proyecto con sus miembros. Rol: miembro.</summary>
public sealed record ObtenerProyectoQuery(Guid ProyectoId) : IRequest<ProyectoDetalleDto>;

public sealed class ObtenerProyectoHandler : IRequestHandler<ObtenerProyectoQuery, ProyectoDetalleDto>
{
    private readonly IProyectoRepository _proyectos;
    private readonly IAutorizacionProyecto _autorizacion;

    public ObtenerProyectoHandler(IProyectoRepository proyectos, IAutorizacionProyecto autorizacion)
    {
        _proyectos = proyectos;
        _autorizacion = autorizacion;
    }

    public async Task<ProyectoDetalleDto> Handle(ObtenerProyectoQuery request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirMiembroAsync(request.ProyectoId, cancellationToken);

        var proyecto = await _proyectos.ObtenerConMiembrosAsync(request.ProyectoId, cancellationToken)
            ?? throw new NoEncontradoException("Proyecto", request.ProyectoId);

        return proyecto.ADetalle();
    }
}
