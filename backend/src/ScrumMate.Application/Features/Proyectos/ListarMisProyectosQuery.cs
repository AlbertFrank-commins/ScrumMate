using MediatR;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Proyectos;

/// <summary>Lista los proyectos donde el usuario es miembro, ordenados por nombre.</summary>
public sealed record ListarMisProyectosQuery() : IRequest<IReadOnlyList<ProyectoResumenDto>>;

public sealed class ListarMisProyectosHandler : IRequestHandler<ListarMisProyectosQuery, IReadOnlyList<ProyectoResumenDto>>
{
    private readonly IProyectoRepository _proyectos;
    private readonly IUsuarioActual _usuarioActual;

    public ListarMisProyectosHandler(IProyectoRepository proyectos, IUsuarioActual usuarioActual)
    {
        _proyectos = proyectos;
        _usuarioActual = usuarioActual;
    }

    public async Task<IReadOnlyList<ProyectoResumenDto>> Handle(ListarMisProyectosQuery request, CancellationToken cancellationToken)
    {
        var usuarioId = _usuarioActual.Id;
        var proyectos = await _proyectos.ListarPorUsuarioAsync(usuarioId, cancellationToken);

        return proyectos
            .Select(p => new ProyectoResumenDto(p.Id, p.Nombre, p.Descripcion, p.ObtenerRol(usuarioId)!.Value, p.Miembros.Count))
            .ToList();
    }
}
