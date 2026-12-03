using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScrumMate.Application.Features.Kanban;
using ScrumMate.Application.Features.Reportes;
using ScrumMate.Application.Features.Sprints;

namespace ScrumMate.Api.Controllers;

/// <summary>Los controllers no tienen lógica: solo envían el command o query a MediatR.</summary>
[ApiController]
[Authorize]
[Route("api/v1/sprints")]
[Produces("application/json")]
public sealed class SprintsController : ControllerBase
{
    private readonly ISender _mediator;

    public SprintsController(ISender mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Detalle del sprint con sus puntos. Rol: miembro.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<SprintDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ObtenerSprintQuery(id), ct));
    }

    /// <summary>Inicia el sprint. Rol: Scrum Master (RN-03).</summary>
    /// <response code="409">RN-01: ya hay un sprint activo, o el sprint no está planificado.</response>
    [HttpPost("{id:guid}/iniciar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Iniciar(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new IniciarSprintCommand(id), ct);
        return NoContent();
    }

    /// <summary>Cierra el sprint; las historias sin terminar vuelven al backlog. Rol: Scrum Master (RN-03).</summary>
    /// <response code="409">RN-06: hay historias en revisión, o el sprint no está activo.</response>
    [HttpPost("{id:guid}/cerrar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cerrar(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new CerrarSprintCommand(id), ct);
        return NoContent();
    }

    /// <summary>Mete una historia del backlog en el sprint. Rol: Scrum Master (RN-03).</summary>
    /// <response code="409">RN-05: la historia no tiene puntos; o está en otro sprint; o el sprint está cerrado.</response>
    [HttpPost("{id:guid}/historias/{historiaId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AgregarHistoria(Guid id, Guid historiaId, CancellationToken ct)
    {
        await _mediator.Send(new AgregarHistoriaASprintCommand(id, historiaId), ct);
        return NoContent();
    }

    /// <summary>Devuelve una historia del sprint al backlog. Rol: Scrum Master (RN-03).</summary>
    /// <response code="409">La historia no está en este sprint, ya está terminada o el sprint está cerrado.</response>
    [HttpDelete("{id:guid}/historias/{historiaId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> QuitarHistoria(Guid id, Guid historiaId, CancellationToken ct)
    {
        await _mediator.Send(new QuitarHistoriaDeSprintCommand(id, historiaId), ct);
        return NoContent();
    }

    /// <summary>Tablero Kanban del sprint: 4 columnas con sus historias y puntos. Rol: miembro.</summary>
    [HttpGet("{id:guid}/tablero")]
    [ProducesResponseType<TableroDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerTablero(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ObtenerTableroQuery(id), ct));
    }

    /// <summary>Burndown: puntos restantes por día contra la línea ideal. Rol: miembro.</summary>
    [HttpGet("{id:guid}/burndown")]
    [ProducesResponseType<BurndownDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerBurndown(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ObtenerBurndownQuery(id), ct));
    }
}
