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
    /// Mueve la historia de columna en el tablero y lo registra en el historial (base del burndown).
    /// RN-07: solo pasa a Hecho desde EnRevision y con todos los criterios cumplidos.
    /// Requiere los criterios cargados. Si el estado no cambia, no hace nada.
    /// </summary>
    public void CambiarEstado(EstadoHistoria nuevoEstado, Guid usuarioId)
    {
        if (!Enum.IsDefined(nuevoEstado))
        {
            throw new ArgumentException("El estado no es válido.", nameof(nuevoEstado));
        }

        if (SprintId is null)
        {
            throw new ReglaNegocioException("HISTORIA-SIN-SPRINT",
                "La historia está en el backlog. Agrégala a un sprint para moverla en el tablero.");
        }

        if (nuevoEstado == Estado)
        {
            return;
        }

        if (nuevoEstado == EstadoHistoria.Hecho)
        {
            if (Estado != EstadoHistoria.EnRevision)
            {
                throw new ReglaNegocioException(ReglasNegocio.HechoDesdeRevisionConCriterios,
                    "Una historia solo pasa a Hecho desde En revisión.");
            }

            var pendientes = _criterios.Count(c => !c.Cumplido);
            if (pendientes > 0)
            {
                throw new ReglaNegocioException(ReglasNegocio.HechoDesdeRevisionConCriterios,
                    $"Faltan {pendientes} criterio(s) de aceptación por cumplir.");
            }
        }

        _historial.Add(HistorialEstado.Registrar(Id, Estado, nuevoEstado, usuarioId));
        Estado = nuevoEstado;
    }

    /// <summary>Asigna un responsable o lo quita con null. Que sea miembro lo comprueba el caso de uso.</summary>
    public void AsignarA(Guid? usuarioId)
    {
        if (usuarioId == Guid.Empty)
        {
            throw new ArgumentException("El usuario no es válido.", nameof(usuarioId));
        }

        AsignadoAId = usuarioId;
    }

    /// <summary>
    /// Marca o desmarca un criterio. Una historia en Hecho no puede perder criterios cumplidos (RN-07):
    /// primero hay que reabrirla. Requiere los criterios cargados.
    /// </summary>
    public CriterioAceptacion MarcarCriterio(Guid criterioId, bool cumplido)
    {
        var criterio = _criterios.FirstOrDefault(c => c.Id == criterioId)
            ?? throw new ReglaNegocioException("CRITERIO-NO-EXISTE", "El criterio no pertenece a esta historia.");

        if (!cumplido && Estado == EstadoHistoria.Hecho)
        {
            throw new ReglaNegocioException(ReglasNegocio.HechoDesdeRevisionConCriterios,
                "La historia está en Hecho. Muévela a otra columna antes de desmarcar un criterio.");
        }

        criterio.MarcarCumplido(cumplido);
        return criterio;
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
