using Microsoft.AspNetCore.Mvc;

namespace ScrumMate.Api.Services;

/// <summary>
/// Respuesta 400 cuando el cuerpo no se puede leer: JSON mal formado, un enum que no existe
/// ("nuevoEstado": "Volando") o una fecha inválida. Usa el mismo formato y el mismo idioma
/// que ManejoErroresMiddleware, en lugar del mensaje en inglés de ASP.NET.
/// </summary>
public static class RespuestaModeloInvalido
{
    private const string Titulo = "Hay datos inválidos en la solicitud.";

    public static IActionResult Crear(ActionContext contexto)
    {
        var errores = new Dictionary<string, string[]>();
        var parametros = contexto.ActionDescriptor.Parameters.Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var (clave, entrada) in contexto.ModelState)
        {
            if (entrada.Errors.Count == 0)
            {
                continue;
            }

            if (clave.StartsWith('$'))
            {
                var campo = clave.TrimStart('$', '.');
                errores[campo.Length == 0 ? "cuerpo" : campo] = campo.Length == 0
                    ? ["El cuerpo no es JSON válido."]
                    : ["El valor enviado no es válido."];
            }
        }

        // Sin errores de JSON concretos: falta el cuerpo o falla un valor de la ruta o la consulta.
        if (errores.Count == 0)
        {
            foreach (var (clave, entrada) in contexto.ModelState.Where(e => e.Value?.Errors.Count > 0))
            {
                if (clave.Length == 0 || parametros.Contains(clave))
                {
                    errores["cuerpo"] = ["El cuerpo de la solicitud es obligatorio."];
                }
                else
                {
                    errores[char.ToLowerInvariant(clave[0]) + clave[1..]] = ["El valor enviado no es válido."];
                }
            }
        }

        var problema = new ValidationProblemDetails(errores)
        {
            Title = Titulo,
            Status = StatusCodes.Status400BadRequest,
            Instance = contexto.HttpContext.Request.Path
        };

        return new BadRequestObjectResult(problema);
    }
}
