using ScrumMate.Domain.Enums;

namespace ScrumMate.Domain.Entities;

/// <summary>Relación usuario–proyecto con su rol. Tabla: miembros_proyecto (PK compuesta).</summary>
public class MiembroProyecto
{
    public Guid ProyectoId { get; private set; }
    public Guid UsuarioId { get; private set; }
    public RolProyecto Rol { get; private set; }
    public DateTime UnidoEn { get; private set; } = DateTime.UtcNow;

    public Usuario? Usuario { get; private set; }

    private MiembroProyecto() { } // EF Core

    public static MiembroProyecto Crear(Guid proyectoId, Guid usuarioId, RolProyecto rol)
    {
        if (usuarioId == Guid.Empty)
        {
            throw new ArgumentException("El usuario es obligatorio.", nameof(usuarioId));
        }

        return new MiembroProyecto { ProyectoId = proyectoId, UsuarioId = usuarioId, Rol = rol };
    }

    public void CambiarRol(RolProyecto rol)
    {
        // TODO (Albert): commit 5.
        throw new NotImplementedException("MiembroProyecto.CambiarRol");
    }
}
