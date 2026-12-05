using System.Text.Json;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Features.Ia;
using ScrumMate.Application.IA.Modelos;

namespace ScrumMate.Api.Controllers;

/// <summary>
/// Asistente de IA. Las respuestas del modelo se guardan como sugerencias pendientes:
/// nada se convierte en datos hasta que el usuario las acepta (RN-10).
/// Si Ollama no está disponible responde 503; si el modelo responde algo inservible, 502.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1")]
[Produces("application/json")]
public sealed class IaController : ControllerBase
{
    private const string FinStream = "[DONE]";

    private readonly ISender _mediator;
    private readonly ILogger<IaController> _logger;

    public IaController(ISender mediator, ILogger<IaController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>Estado del asistente de IA: si Ollama responde y el modelo está descargado.</summary>
    [HttpGet("ia/estado")]
    [ProducesResponseType<EstadoIaDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerEstado(CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ObtenerEstadoIaQuery(), ct));
    }

    /// <summary>Propone de 3 a 6 historias a partir de una idea. Rol: Product Owner. No las guarda (RN-10).</summary>
    [HttpPost("proyectos/{id:guid}/ia/historias")]
    [ProducesResponseType<SugerenciaHistoriasDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GenerarHistorias(Guid id, [FromBody] GenerarHistoriasCommand comando, CancellationToken ct)
    {
        return Ok(await _mediator.Send(comando with { ProyectoId = id }, ct));
    }

    /// <summary>Propone criterios Dado / Cuando / Entonces para la historia. Rol: Product Owner.</summary>
    [HttpPost("historias/{id:guid}/ia/criterios")]
    [ProducesResponseType<SugerenciaCriteriosDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GenerarCriterios(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new GenerarCriteriosCommand(id), ct));
    }

    /// <summary>Sugiere puntos (1, 2, 3, 5, 8, 13 o 21) con su justificación. Rol: miembro.</summary>
    [HttpPost("historias/{id:guid}/ia/estimacion")]
    [ProducesResponseType<EstimacionSugeridaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> SugerirEstimacion(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new SugerirEstimacionCommand(id), ct));
    }

    /// <summary>Resume avance, bloqueos y riesgos del sprint. Rol: miembro. Es informativo.</summary>
    [HttpPost("sprints/{id:guid}/ia/resumen")]
    [ProducesResponseType<ResumenSprintDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ResumirSprint(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ResumirSprintCommand(id), ct));
    }

    /// <summary>
    /// Chat sobre el proyecto en streaming (text/event-stream). Rol: miembro.
    /// Cada evento es <c>data: "&lt;fragmento en JSON&gt;"</c> y el último es <c>data: [DONE]</c>.
    /// Los errores antes del primer fragmento (400, 403, 503) llegan como ProblemDetails normales.
    /// </summary>
    [HttpPost("proyectos/{id:guid}/ia/chat")]
    [Produces("text/event-stream")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task Chat(Guid id, [FromBody] ChatProyectoCommand comando, CancellationToken ct)
    {
        await using var fragmentos = _mediator.CreateStream(comando with { ProyectoId = id }, ct).GetAsyncEnumerator(ct);

        // El primer fragmento se pide antes de escribir nada: si falla (validación, permisos, Ollama apagado),
        // el middleware de errores todavía puede responder con su ProblemDetails y su código.
        var hayMas = await fragmentos.MoveNextAsync();

        Response.StatusCode = StatusCodes.Status200OK;
        Response.ContentType = "text/event-stream; charset=utf-8";
        Response.Headers.CacheControl = "no-cache";
        Response.Headers["X-Accel-Buffering"] = "no"; // Nginx no debe acumular el stream.

        try
        {
            while (hayMas)
            {
                await EscribirEventoAsync(JsonSerializer.Serialize(fragmentos.Current), ct);
                hayMas = await fragmentos.MoveNextAsync();
            }
        }
        catch (Exception ex) when (ex is IaNoDisponibleException or RespuestaIaInvalidaException && !ct.IsCancellationRequested)
        {
            // La respuesta ya empezó: el aviso viaja como un último fragmento de texto.
            _logger.LogWarning("El chat de IA se interrumpió: {Motivo}", ex.Message);
            await EscribirEventoAsync(JsonSerializer.Serialize($"\n\n[El asistente se interrumpió: {ex.Message}]"), ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            return; // El usuario cerró el chat.
        }

        await EscribirEventoAsync(FinStream, ct);
    }

    /// <summary>
    /// RN-10: convierte la sugerencia en datos. Historias → las crea en el backlog (PO); Criterios → los agrega (PO);
    /// Estimacion → estima la historia (miembro). <c>salidaEditadaJson</c> es opcional: la versión que el usuario revisó.
    /// </summary>
    /// <response code="409">La sugerencia ya se aceptó o rechazó, o es solo informativa (resumen o chat).</response>
    [HttpPost("ia/sugerencias/{id:guid}/aceptar")]
    [ProducesResponseType<SugerenciaAceptadaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AceptarSugerencia(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] AceptarSugerenciaCommand? comando, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new AceptarSugerenciaCommand(id, comando?.SalidaEditadaJson), ct));
    }

    /// <summary>Descarta la sugerencia sin crear nada. Rol: miembro.</summary>
    [HttpPost("ia/sugerencias/{id:guid}/rechazar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RechazarSugerencia(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new RechazarSugerenciaCommand(id), ct);
        return NoContent();
    }

    private async Task EscribirEventoAsync(string dato, CancellationToken ct)
    {
        await Response.WriteAsync($"data: {dato}\n\n", ct);
        await Response.Body.FlushAsync(ct);
    }
}
