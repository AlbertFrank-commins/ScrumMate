using ScrumMate.Domain.Common;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Domain.Entities;

/// <summary>Historia de usuario del backlog. Tabla: historias.</summary>
public class Historia : EntidadBase
{
    public const int TituloMaximo = 200;
    public const int DescripcionMaxima = 4000;

    private readonly List<CriterioAceptacion> _criterios = new();
    private readonly List<HistorialEstado> _historial = new();

    public Guid ProyectoId { get; private set; }
    public Guid? EpicaId { get; private set; }
    public Guid? SprintId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public Prioridad Prioridad { get; private set; } = Prioridad.Media;
    public int? Puntos { get; private set; }
    public EstadoHistoria Estado { get; private set; } = EstadoHistoria.PorHacer;
    public int OrdenBacklog { get; private set; }
    public Guid? AsignadoAId { get; private set; }

    public IReadOnlyCollection<CriterioAceptacion> Criterios => _criterios;
    public IReadOnlyCollection<HistorialEstado> Historial => _historial;

    private Historia() { } // EF Core

    public static Historia Crear(Guid proyectoId, string titulo, string? descripcion, Prioridad prioridad, Guid? epicaId, int ordenBacklog)
    {
        if (proyectoId == Guid.Empty)
        {
            throw new ArgumentException("El proyecto es obligatorio.", nameof(proyectoId));
        }

        var historia = new Historia { ProyectoId = proyectoId };
        historia.Actualizar(titulo, descripcion, prioridad, epicaId);
        historia.CambiarOrden(ordenBacklog);
        return historia;
    }

    public void Actualizar(string titulo, string? descripcion, Prioridad prioridad, Guid? epicaId)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new ArgumentException("El título de la historia es obligatorio.", nameof(titulo));
        }

        var limpio = titulo.Trim();
        if (limpio.Length > TituloMaximo)
        {
            throw new ArgumentException($"El título no puede superar {TituloMaximo} caracteres.", nameof(titulo));
        }

        var descripcionLimpia = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();
        if (descripcionLimpia?.Length > DescripcionMaxima)
        {
            throw new ArgumentException($"La descripción no puede superar {DescripcionMaxima} caracteres.", nameof(descripcion));
        }

        if (!Enum.IsDefined(prioridad))
        {
            throw new ArgumentException("La prioridad no es válida.", nameof(prioridad));
        }

        Titulo = limpio;
        Descripcion = descripcionLimpia;
        Prioridad = prioridad;
        EpicaId = epicaId;
    }

    /// <summary>RN-04: solo 1, 2, 3, 5, 8, 13 o 21 (ver ReglasNegocio.PuntosPermitidos).</summary>
    public void Estimar(int puntos)
    {
        if (!ReglasNegocio.PuntosPermitidos.Contains(puntos))
        {
            throw new ReglaNegocioException(ReglasNegocio.PuntosFibonacci,
                $"{puntos} no es una estimación válida. Usa 1, 2, 3, 5, 8, 13 o 21.");
        }

        Puntos = puntos;
    }

    /// <summary>
    /// RN-07: solo pasa a Hecho desde EnRevision y con todos los criterios cumplidos.
    /// Registra el cambio en el historial (base del burndown).
    /// </summary>
    public void CambiarEstado(EstadoHistoria nuevoEstado, Guid usuarioId)
    {
        // TODO (Albert): commit 8.
        throw new NotImplementedException("Historia.CambiarEstado");
    }

    public void AsignarA(Guid? usuarioId)
    {
        // TODO (Albert): commit 8.
        throw new NotImplementedException("Historia.AsignarA");
    }

    public CriterioAceptacion AgregarCriterio(string dado, string cuando, string entonces)
    {
        var criterio = CriterioAceptacion.Crear(Id, dado, cuando, entonces);
        _criterios.Add(criterio);
        return criterio;
    }

    /// <summary>RN-05: una historia sin puntos no puede entrar a un sprint. Usar Sprint.AgregarHistoria.</summary>
    public void MoverASprint(Guid sprintId)
    {
        if (sprintId == Guid.Empty)
        {
            throw new ArgumentException("El sprint es obligatorio.", nameof(sprintId));
        }

        if (Puntos is null)
        {
            throw new ReglaNegocioException(ReglasNegocio.HistoriaSinPuntosNoEntra,
                "La historia no tiene puntos. Estímala antes de agregarla al sprint.");
        }

        SprintId = sprintId;
    }

    /// <summary>Sale del sprint y vuelve al backlog como PorHacer.</summary>
    public void DevolverABacklog()
    {
        SprintId = null;
        Estado = EstadoHistoria.PorHacer;
    }

    public void CambiarOrden(int ordenBacklog)
    {
        if (ordenBacklog < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(ordenBacklog), "El orden del backlog empieza en 1.");
        }

        OrdenBacklog = ordenBacklog;
    }
}
