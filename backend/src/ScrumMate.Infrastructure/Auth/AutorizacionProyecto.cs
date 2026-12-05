using Microsoft.EntityFrameworkCore;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Enums;
using ScrumMate.Infrastructure.Persistence;

namespace ScrumMate.Infrastructure.Auth;

/// <summary>
/// Comprueba el rol del usuario actual en un proyecto.
/// Proyecto inexistente → 404; usuario que no es miembro o sin el rol pedido → 403.
/// </summary>
public sealed class AutorizacionProyecto : IAutorizacionProyecto
{
    private readonly AppDbContext _db;
    private readonly IUsuarioActual _usuarioActual;

    public AutorizacionProyecto(AppDbContext db, IUsuarioActual usuarioActual)
    {
        _db = db;
        _usuarioActual = usuarioActual;
    }

    public Task<RolProyecto?> ObtenerRolAsync(Guid proyectoId, CancellationToken ct = default)
    {
        var usuarioId = _usuarioActual.Id;
        return _db.MiembrosProyecto
            .Where(m => m.ProyectoId == proyectoId && m.UsuarioId == usuarioId)
            .Select(m => (RolProyecto?)m.Rol)
            .FirstOrDefaultAsync(ct);
    }

    public async Task ExigirMiembroAsync(Guid proyectoId, CancellationToken ct = default)
    {
        await ObtenerRolExigidoAsync(proyectoId, ct);
    }

    public async Task ExigirRolAsync(Guid proyectoId, IReadOnlyCollection<RolProyecto> roles, CancellationToken ct = default)
    {
        var rol = await ObtenerRolExigidoAsync(proyectoId, ct);
        if (!roles.Contains(rol))
        {
            var nombres = string.Join(" o ", roles.Select(NombreRol));
            throw new ProhibidoException($"Esta acción requiere el rol {nombres}.");
        }
    }

    private async Task<RolProyecto> ObtenerRolExigidoAsync(Guid proyectoId, CancellationToken ct)
    {
        var rol = await ObtenerRolAsync(proyectoId, ct);
        if (rol is not null)
        {
            return rol.Value;
        }

        if (!await _db.Proyectos.AnyAsync(p => p.Id == proyectoId, ct))
        {
            throw new NoEncontradoException("Proyecto", proyectoId);
        }

        throw new ProhibidoException("No eres miembro de este proyecto.");
    }

    private static string NombreRol(RolProyecto rol) => rol switch
    {
        RolProyecto.ProductOwner => "Product Owner",
        RolProyecto.ScrumMaster => "Scrum Master",
        _ => "Desarrollador",
    };
}
