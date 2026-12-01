using ScrumMate.Domain.Common;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Domain.Entities;

/// <summary>Proyecto Scrum con sus miembros, épicas, historias y sprints. Tabla: proyectos.</summary>
public class Proyecto : EntidadBase
{
    public const int NombreMaximo = 120;
    public const int DescripcionMaxima = 1000;

    private readonly List<MiembroProyecto> _miembros = new();
    private readonly List<Epica> _epicas = new();
    private readonly List<Sprint> _sprints = new();

    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public Guid PropietarioId { get; private set; }

    public IReadOnlyCollection<MiembroProyecto> Miembros => _miembros;
    public IReadOnlyCollection<Epica> Epicas => _epicas;
    public IReadOnlyCollection<Sprint> Sprints => _sprints;

    private Proyecto() { } // EF Core

    /// <summary>Crea el proyecto y agrega al creador como Product Owner.</summary>
    public static Proyecto Crear(string nombre, string? descripcion, Guid propietarioId)
    {
        if (propietarioId == Guid.Empty)
        {
            throw new ArgumentException("El propietario es obligatorio.", nameof(propietarioId));
        }

        var proyecto = new Proyecto { PropietarioId = propietarioId };
        proyecto.Actualizar(nombre, descripcion);
        proyecto.AgregarMiembro(propietarioId, RolProyecto.ProductOwner);
        return proyecto;
    }

    public void Actualizar(string nombre, string? descripcion)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre del proyecto es obligatorio.", nameof(nombre));
        }

        var limpio = nombre.Trim();
        if (limpio.Length > NombreMaximo)
        {
            throw new ArgumentException($"El nombre no puede superar {NombreMaximo} caracteres.", nameof(nombre));
        }

        var descripcionLimpia = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();
        if (descripcionLimpia?.Length > DescripcionMaxima)
        {
            throw new ArgumentException($"La descripción no puede superar {DescripcionMaxima} caracteres.", nameof(descripcion));
        }

        Nombre = limpio;
        Descripcion = descripcionLimpia;
    }

    public MiembroProyecto AgregarMiembro(Guid usuarioId, RolProyecto rol)
    {
        if (_miembros.Any(m => m.UsuarioId == usuarioId))
        {
            throw new ReglaNegocioException("MIEMBRO-DUPLICADO", "El usuario ya es miembro del proyecto.");
        }

        var miembro = MiembroProyecto.Crear(Id, usuarioId, rol);
        _miembros.Add(miembro);
        return miembro;
    }

    public void CambiarRolMiembro(Guid usuarioId, RolProyecto rol)
    {
        // TODO (Albert): commit 5. RN-09 si se le quita el rol al único Product Owner.
        throw new NotImplementedException("Proyecto.CambiarRolMiembro");
    }

    public void QuitarMiembro(Guid usuarioId)
    {
        // TODO (Albert): commit 5. RN-09 – un proyecto siempre tiene al menos un Product Owner.
        throw new NotImplementedException("Proyecto.QuitarMiembro");
    }

    /// <summary>Rol del usuario en el proyecto, o null si no es miembro.</summary>
    public RolProyecto? ObtenerRol(Guid usuarioId) =>
        _miembros.FirstOrDefault(m => m.UsuarioId == usuarioId)?.Rol;

    /// <summary>Sprint con Estado Activo (RN-01: como máximo uno).</summary>
    public Sprint? SprintActivo() => _sprints.FirstOrDefault(s => s.Estado == EstadoSprint.Activo);
}
