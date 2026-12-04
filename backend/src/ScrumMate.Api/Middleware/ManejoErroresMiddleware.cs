using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Domain.Common;

namespace ScrumMate.Api.Middleware;

/// <summary>
/// Convierte excepciones en respuestas ProblemDetails (application/problem+json):
/// ValidationException y ArgumentException → 400, CredencialesInvalidasException → 401,
/// ProhibidoException → 403, NoEncontradoException → 404, ConflictoException y ReglaNegocioException → 409,
/// NotImplementedException → 501 (métodos aún vacíos), RespuestaIaInvalidaException → 502,
/// IaNoDisponibleException → 503, cualquier otra → 500.
/// </summary>
public sealed class ManejoErroresMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ManejoErroresMiddleware> _logger;

    public ManejoErroresMiddleware(RequestDelegate next, ILogger<ManejoErroresMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            var problema = Convertir(ex, context);
            if (problema.Status is StatusCodes.Status502BadGateway or StatusCodes.Status503ServiceUnavailable)
            {
                // La IA es opcional: se avisa en el log sin tratarlo como un fallo de la API.
                _logger.LogWarning("IA sin respuesta válida en {Ruta}: {Motivo}", context.Request.Path, ex.Message);
            }
            else if (problema.Status >= 500)
            {
                _logger.LogError(ex, "Error no controlado en {Ruta}", context.Request.Path);
            }

            context.Response.StatusCode = problema.Status ?? 500;
            // Se serializa con el tipo real para incluir "errors" en ValidationProblemDetails.
            await context.Response.WriteAsJsonAsync(problema, problema.GetType(), options: null, contentType: "application/problem+json");
        }
    }

    private static ProblemDetails Convertir(Exception ex, HttpContext context)
    {
        ProblemDetails problema = ex switch
        {
            ValidationException v => new ValidationProblemDetails(
                v.Errors
                    .GroupBy(e => CamelCase(e.PropertyName))
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Hay datos inválidos en la solicitud.",
            },
            ArgumentException a => Crear(StatusCodes.Status400BadRequest, "Datos inválidos.", a.Message),
            CredencialesInvalidasException c => Crear(StatusCodes.Status401Unauthorized, c.Message),
            ProhibidoException p => Crear(StatusCodes.Status403Forbidden, "No tienes permiso para esta acción.", p.Message),
            NoEncontradoException n => Crear(StatusCodes.Status404NotFound, "No encontrado.", n.Message),
            ConflictoException c => Crear(StatusCodes.Status409Conflict, c.Message),
            ReglaNegocioException r => Crear(StatusCodes.Status409Conflict, r.Message, $"Regla {r.Codigo}"),
            RespuestaIaInvalidaException ia => Crear(StatusCodes.Status502BadGateway,
                "El asistente de IA respondió algo que no se pudo usar. Inténtalo de nuevo.", ia.Message),
            IaNoDisponibleException ia => Crear(StatusCodes.Status503ServiceUnavailable, "El asistente de IA no está disponible.", ia.Message),
            NotImplementedException => Crear(StatusCodes.Status501NotImplemented, "Esta funcionalidad todavía no está implementada.", ex.Message),
            _ => Crear(StatusCodes.Status500InternalServerError, "Ocurrió un error inesperado."),
        };

        problema.Instance = context.Request.Path;
        return problema;
    }

    private static ProblemDetails Crear(int status, string titulo, string? detalle = null) =>
        new() { Status = status, Title = titulo, Detail = detalle };

    private static string CamelCase(string nombre) =>
        string.IsNullOrEmpty(nombre) ? nombre : char.ToLowerInvariant(nombre[0]) + nombre[1..];
}
