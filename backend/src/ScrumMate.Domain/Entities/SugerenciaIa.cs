using ScrumMate.Domain.Common;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Domain.Entities;

/// <summary>
/// Respuesta del LLM guardada para auditoría. RN-10: no se convierte en datos hasta que el usuario la acepta.
/// Tabla: sugerencias_ia (salida_json es jsonb).
/// </summary>
public class SugerenciaIa : EntidadBase
{
    public const int ModeloMaximo = 50;

    public Guid ProyectoId { get; private set; }
    public Guid UsuarioId { get; private set; }
    public TipoSugerencia Tipo { get; private set; }

    /// <summary>Historia (criterios, estimación) o sprint (resumen) sobre el que trata la sugerencia. Null en historias y chat.</summary>
    public Guid? ObjetivoId { get; private set; }

    public string Entrada { get; private set; } = string.Empty;
    public string SalidaJson { get; private set; } = "{}";

    /// <summary>null: pendiente · true: aceptada · false: rechazada.</summary>
    public bool? Aceptada { get; private set; }

    public string Modelo { get; private set; } = string.Empty;
    public int DuracionMs { get; private set; }

    private SugerenciaIa() { } // EF Core

    public static SugerenciaIa Crear(Guid proyectoId, Guid usuarioId, TipoSugerencia tipo, Guid? objetivoId, string entrada, string salidaJson, string modelo, int duracionMs)
    {
        if (proyectoId == Guid.Empty)
        {
            throw new ArgumentException("El proyecto es obligatorio.", nameof(proyectoId));
        }

        if (usuarioId == Guid.Empty)
        {
            throw new ArgumentException("El usuario es obligatorio.", nameof(usuarioId));
        }

        if (!Enum.IsDefined(tipo))
        {
            throw new ArgumentException("El tipo de sugerencia no es válido.", nameof(tipo));
        }

        if (string.IsNullOrWhiteSpace(salidaJson))
        {
            throw new ArgumentException("La salida del modelo es obligatoria.", nameof(salidaJson));
        }

        var modeloLimpio = string.IsNullOrWhiteSpace(modelo) ? "desconocido" : modelo.Trim();

        return new SugerenciaIa
        {
            ProyectoId = proyectoId,
            UsuarioId = usuarioId,
            Tipo = tipo,
            ObjetivoId = objetivoId,
            Entrada = entrada?.Trim() ?? string.Empty,
            SalidaJson = salidaJson,
            Modelo = modeloLimpio.Length > ModeloMaximo ? modeloLimpio[..ModeloMaximo] : modeloLimpio,
            DuracionMs = Math.Max(duracionMs, 0)
        };
    }

    /// <summary>Solo las historias, los criterios y la estimación se convierten en datos. El resumen y el chat son informativos.</summary>
    public bool EsAceptable => Tipo is TipoSugerencia.Historias or TipoSugerencia.Criterios or TipoSugerencia.Estimacion;

    /// <summary>Comprueba, antes de crear nada, que la sugerencia sigue pendiente y que se puede aceptar.</summary>
    public void ExigirAceptable()
    {
        ExigirPendiente();

        if (!EsAceptable)
        {
            throw new ReglaNegocioException("SUGERENCIA-NO-ACEPTABLE",
                "Esta sugerencia es solo informativa: no hay nada que guardar.");
        }
    }

    /// <summary>RN-10: marca la sugerencia como aceptada; opcionalmente con la versión editada por el usuario.</summary>
    public void Aceptar(string? salidaEditadaJson)
    {
        ExigirAceptable();

        if (!string.IsNullOrWhiteSpace(salidaEditadaJson))
        {
            SalidaJson = salidaEditadaJson;
        }

        Aceptada = true;
    }

    public void Rechazar()
    {
        ExigirPendiente();
        Aceptada = false;
    }

    private void ExigirPendiente()
    {
        if (Aceptada is not null)
        {
            throw new ReglaNegocioException(ReglasNegocio.SugerenciaRequiereAceptacion,
                Aceptada.Value ? "Esta sugerencia ya fue aceptada." : "Esta sugerencia ya fue rechazada.");
        }
    }
}
