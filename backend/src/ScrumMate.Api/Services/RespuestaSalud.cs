using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ScrumMate.Api.Services;

/// <summary>Respuesta JSON de /health/ready con el estado de cada dependencia.</summary>
public static class RespuestaSalud
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        // Deja las tildes legibles ("está") en lugar de "est\u00E1".
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static Task EscribirAsync(HttpContext context, HealthReport reporte)
    {
        var cuerpo = new
        {
            estado = reporte.Status.ToString(),
            dependencias = reporte.Entries.ToDictionary(
                e => e.Key,
                e => new { estado = e.Value.Status.ToString(), detalle = e.Value.Description }),
        };

        context.Response.ContentType = "application/json; charset=utf-8";
        return context.Response.WriteAsync(JsonSerializer.Serialize(cuerpo, Json));
    }
}
