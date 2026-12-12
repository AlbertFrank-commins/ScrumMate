using System.Text.Json;
using System.Text.Json.Serialization;
using ScrumMate.Application.IA.Modelos;
using ScrumMate.Domain.Common;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.IA;

/// <summary>
/// Reglas de contenido de cada respuesta del modelo, además del formato que revisa LlmRespuestaValidator.
/// Se usan al generar (para reintentar) y al aceptar una versión editada por el usuario.
/// </summary>
public static class RespuestasIa
{
    public const int MaximoHistorias = 6;
    public const int MaximoCriterios = 5;

    /// <summary>JSON que se guarda en sugerencias_ia.salida_json (camelCase, enums como texto).</summary>
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public static string Serializar<T>(T valor) => JsonSerializer.Serialize(valor, Json);

    /// <summary>Recorta textos largos y limita la cantidad. Devuelve el motivo si no sirve.</summary>
    public static string? Normalizar(ref RespuestaHistorias respuesta)
    {
        if (respuesta.Historias.Count == 0)
        {
            return "La lista \"historias\" está vacía.";
        }

        respuesta = new RespuestaHistorias(respuesta.Historias
            .Take(MaximoHistorias)
            .Select(h => h with
            {
                Titulo = Recortar(h.Titulo, Historia.TituloMaximo),
                ComoUn = Recortar(h.ComoUn, 300),
                Quiero = Recortar(h.Quiero, 1500),
                Para = Recortar(h.Para, 1500),
            })
            .ToList());
        return null;
    }

    public static string? Normalizar(ref RespuestaCriterios respuesta)
    {
        if (respuesta.Criterios.Count == 0)
        {
            return "La lista \"criterios\" está vacía.";
        }

        respuesta = new RespuestaCriterios(respuesta.Criterios
            .Take(MaximoCriterios)
            .Select(c => new CriterioSugeridoDto(
                Recortar(c.Dado, CriterioAceptacion.TextoMaximo),
                Recortar(c.Cuando, CriterioAceptacion.TextoMaximo),
                Recortar(c.Entonces, CriterioAceptacion.TextoMaximo)))
            .ToList());
        return null;
    }

    /// <summary>Texto que se muestra cuando el modelo sugiere puntos válidos sin explicar por qué.</summary>
    public const string JustificacionPorDefecto = "El modelo no dio una justificación; revisa la estimación con el equipo.";

    public static string? Normalizar(ref RespuestaEstimacion respuesta)
    {
        if (!ReglasNegocio.PuntosPermitidos.Contains(respuesta.Puntos))
        {
            return $"\"puntos\" vale {respuesta.Puntos}; debe ser uno de {string.Join(", ", ReglasNegocio.PuntosPermitidos)}.";
        }

        // Un modelo pequeño a veces deja la justificación vacía; los puntos siguen siendo útiles (defecto A-01).
        respuesta = respuesta with
        {
            Justificacion = string.IsNullOrWhiteSpace(respuesta.Justificacion)
                ? JustificacionPorDefecto
                : Recortar(respuesta.Justificacion, 1000),
        };
        return null;
    }

    public static string? Normalizar(ref RespuestaResumen respuesta)
    {
        respuesta = respuesta with
        {
            Avance = Recortar(respuesta.Avance, 2000),
            Recomendacion = Recortar(respuesta.Recomendacion, 2000),
            Bloqueos = respuesta.Bloqueos.Select(b => Recortar(b, 500)).Take(10).ToList(),
            Riesgos = respuesta.Riesgos.Select(r => Recortar(r, 500)).Take(10).ToList(),
        };
        return null;
    }

    /// <summary>"Como {comoUn}, quiero {quiero} para {para}." Es la descripción de la historia creada al aceptar.</summary>
    public static string Descripcion(HistoriaSugeridaDto historia) =>
        Recortar($"Como {historia.ComoUn.Trim()}, quiero {historia.Quiero.Trim()} para {historia.Para.Trim()}.", Historia.DescripcionMaxima);

    private static string Recortar(string texto, int maximo)
    {
        var limpio = texto.Trim();
        return limpio.Length <= maximo ? limpio : limpio[..(maximo - 1)].TrimEnd() + "…";
    }
}
