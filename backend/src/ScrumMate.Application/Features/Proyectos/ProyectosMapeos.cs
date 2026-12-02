using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.Features.Proyectos;

internal static class ProyectosMapeos
{
    public static ProyectoDetalleDto ADetalle(this Proyecto proyecto) => new(
        proyecto.Id,
        proyecto.Nombre,
        proyecto.Descripcion,
        proyecto.Miembros
            .OrderBy(m => m.Rol)
            .ThenBy(m => m.Usuario?.Nombre)
            .Select(m => new MiembroDto(m.UsuarioId, m.Usuario?.Nombre ?? string.Empty, m.Usuario?.Email ?? string.Empty, m.Rol))
            .ToList());
}
