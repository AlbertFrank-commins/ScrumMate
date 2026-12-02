using ScrumMate.Domain.Common;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Domain.Entities;

/// <summary>Registro de cada cambio de estado de una historia. Tabla: historial_estados.</summary>
public class HistorialEstado : EntidadBase
{
    public Guid HistoriaId { get; private set; }
    public EstadoHistoria EstadoAnterior { get; private set; }
    public EstadoHistoria EstadoNuevo { get; private set; }
    public Guid UsuarioId { get; private set; }
    public DateTime Fecha { get; private set; } = DateTime.UtcNow;

    private HistorialEstado() { } // EF Core

    /// <summary>Guarda quién movió la historia, de qué estado a cuál y cuándo (UTC).</summary>
    public static HistorialEstado Registrar(Guid historiaId, EstadoHistoria anterior, EstadoHistoria nuevo, Guid usuarioId)
    {
        if (historiaId == Guid.Empty)
        {
            throw new ArgumentException("La historia es obligatoria.", nameof(historiaId));
        }

        if (usuarioId == Guid.Empty)
        {
            throw new ArgumentException("El usuario es obligatorio.", nameof(usuarioId));
        }

        if (anterior == nuevo)
        {
            throw new ArgumentException("El estado nuevo debe ser distinto del anterior.", nameof(nuevo));
        }

        return new HistorialEstado
        {
            HistoriaId = historiaId,
            EstadoAnterior = anterior,
            EstadoNuevo = nuevo,
            UsuarioId = usuarioId,
            Fecha = DateTime.UtcNow
        };
    }
}
