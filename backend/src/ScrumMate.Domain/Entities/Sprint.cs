using ScrumMate.Domain.Common;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Domain.Entities;

/// <summary>Iteración de 1 a 4 semanas. Tabla: sprints.</summary>
public class Sprint : EntidadBase
{
    public const int NombreMaximo = 80;
    public const int MetaMaxima = 500;

    /// <summary>RN-08: duración mínima en días, contando el día de inicio y el de fin.</summary>
    public const int DiasMinimos = 7;

    /// <summary>RN-08: duración máxima en días, contando el día de inicio y el de fin.</summary>
    public const int DiasMaximos = 28;

    private readonly List<Historia> _historias = new();

    public Guid ProyectoId { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string? Meta { get; private set; }
    public DateOnly FechaInicio { get; private set; }
    public DateOnly FechaFin { get; private set; }
    public EstadoSprint Estado { get; private set; } = EstadoSprint.Planificado;

    /// <summary>
    /// Puntos que había en el sprint justo antes de cerrarlo. Se guardan porque al cerrar
    /// las historias sin terminar vuelven al backlog y ya no se pueden sumar.
    /// </summary>
    public int? PuntosComprometidosAlCierre { get; private set; }

    public IReadOnlyCollection<Historia> Historias => _historias;

    private Sprint() { } // EF Core

    /// <summary>RN-08: fin posterior al inicio y duración de 1 a 4 semanas.</summary>
    public static Sprint Crear(Guid proyectoId, string nombre, string? meta, DateOnly fechaInicio, DateOnly fechaFin)
    {
        if (proyectoId == Guid.Empty)
        {
            throw new ArgumentException("El proyecto es obligatorio.", nameof(proyectoId));
        }

        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre del sprint es obligatorio.", nameof(nombre));
        }

        var nombreLimpio = nombre.Trim();
        if (nombreLimpio.Length > NombreMaximo)
        {
            throw new ArgumentException($"El nombre no puede superar {NombreMaximo} caracteres.", nameof(nombre));
        }

        var metaLimpia = string.IsNullOrWhiteSpace(meta) ? null : meta.Trim();
        if (metaLimpia?.Length > MetaMaxima)
        {
            throw new ArgumentException($"La meta no puede superar {MetaMaxima} caracteres.", nameof(meta));
        }

        if (fechaFin <= fechaInicio)
        {
            throw new ReglaNegocioException(ReglasNegocio.FechasSprintValidas,
                "La fecha de fin debe ser posterior a la fecha de inicio.");
        }

        var dias = fechaFin.DayNumber - fechaInicio.DayNumber + 1;
        if (dias < DiasMinimos || dias > DiasMaximos)
        {
            throw new ReglaNegocioException(ReglasNegocio.FechasSprintValidas,
                $"El sprint debe durar entre 1 y 4 semanas ({DiasMinimos} a {DiasMaximos} días). Ahora dura {dias} días.");
        }

        return new Sprint
        {
            ProyectoId = proyectoId,
            Nombre = nombreLimpio,
            Meta = metaLimpia,
            FechaInicio = fechaInicio,
            FechaFin = fechaFin
        };
    }

    /// <summary>RN-01: no se inicia si el proyecto ya tiene un sprint activo.</summary>
    public void Iniciar(bool existeOtroSprintActivo)
    {
        if (Estado != EstadoSprint.Planificado)
        {
            throw new ReglaNegocioException("SPRINT-NO-PLANIFICADO",
                $"Solo se puede iniciar un sprint planificado. Este sprint está {Estado}.");
        }

        if (existeOtroSprintActivo)
        {
            throw new ReglaNegocioException(ReglasNegocio.UnSprintActivo,
                "El proyecto ya tiene un sprint activo. Ciérralo antes de iniciar otro.");
        }

        Estado = EstadoSprint.Activo;
    }

    /// <summary>
    /// RN-06: no se cierra con historias EnRevision; las PorHacer y EnProgreso vuelven al backlog.
    /// </summary>
    public void Cerrar()
    {
        if (Estado != EstadoSprint.Activo)
        {
            throw new ReglaNegocioException("SPRINT-NO-ACTIVO",
                $"Solo se puede cerrar un sprint activo. Este sprint está {Estado}.");
        }

        var enRevision = _historias.Count(h => h.Estado == EstadoHistoria.EnRevision);
        if (enRevision > 0)
        {
            throw new ReglaNegocioException(ReglasNegocio.CierreSprintConRevision,
                $"Hay {enRevision} historia(s) en revisión. Apruébalas o devuélvelas antes de cerrar el sprint.");
        }

        PuntosComprometidosAlCierre = PuntosComprometidos();

        foreach (var pendiente in _historias.Where(h => h.Estado != EstadoHistoria.Hecho).ToList())
        {
            pendiente.DevolverABacklog();
            _historias.Remove(pendiente);
        }

        Estado = EstadoSprint.Cerrado;
    }

    /// <summary>RN-05: la historia debe tener puntos.</summary>
    public void AgregarHistoria(Historia historia)
    {
        ArgumentNullException.ThrowIfNull(historia);
        ExigirNoCerrado();

        if (historia.ProyectoId != ProyectoId)
        {
            throw new ReglaNegocioException("HISTORIA-OTRO-PROYECTO", "La historia no pertenece al proyecto de este sprint.");
        }

        if (historia.SprintId == Id)
        {
            return;
        }

        if (historia.SprintId is not null)
        {
            throw new ReglaNegocioException("HISTORIA-EN-OTRO-SPRINT",
                "La historia ya está en otro sprint. Quítala de ese sprint primero.");
        }

        historia.MoverASprint(Id);
        _historias.Add(historia);
    }

    public void QuitarHistoria(Historia historia)
    {
        ArgumentNullException.ThrowIfNull(historia);
        ExigirNoCerrado();

        if (historia.SprintId != Id)
        {
            throw new ReglaNegocioException("HISTORIA-NO-EN-SPRINT", "La historia no está en este sprint.");
        }

        if (historia.Estado == EstadoHistoria.Hecho)
        {
            throw new ReglaNegocioException("HISTORIA-TERMINADA", "Una historia terminada no se puede quitar del sprint.");
        }

        historia.DevolverABacklog();
        _historias.Remove(historia);
    }

    /// <summary>Puntos de las historias del sprint; si está cerrado, los que había al cerrarlo.</summary>
    public int PuntosComprometidos() => PuntosComprometidosAlCierre ?? _historias.Sum(h => h.Puntos ?? 0);

    public int PuntosCompletados() => _historias.Where(h => h.Estado == EstadoHistoria.Hecho).Sum(h => h.Puntos ?? 0);

    private void ExigirNoCerrado()
    {
        if (Estado == EstadoSprint.Cerrado)
        {
            throw new ReglaNegocioException("SPRINT-CERRADO", "El sprint está cerrado y ya no se puede modificar.");
        }
    }
}
