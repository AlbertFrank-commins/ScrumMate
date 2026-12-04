using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Application.Features.Kanban;

namespace ScrumMate.Api.Controllers;

/// <summary>Los controllers no tienen lógica: solo envían el command o query a MediatR.</summary>
[ApiController]
[Authorize]
[Route("api/v1/historias")]
[Produces("application/json")]
public sealed class HistoriasController : ControllerBase
{
    private readonly ISender _mediator;

    public HistoriasController(ISender mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Detalle de la historia con sus criterios. Rol: miembro.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<HistoriaDetalleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ObtenerHistoriaQuery(id), ct));
    }

    /// <summary>Edita título, descripción, prioridad y épica. Rol: Product Owner (RN-02).</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<HistoriaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Actualizar(Guid id, [FromBody] ActualizarHistoriaCommand comando, CancellationToken ct)
    {
        return Ok(await _mediator.Send(comando with { HistoriaId = id }, ct));
    }

    /// <summary>Elimina una historia que no está en un sprint. Rol: Product Owner (RN-02).</summary>
    /// <response code="409">La historia está en un sprint.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new EliminarHistoriaCommand(id), ct);
        return NoContent();
    }

    /// <summary>Estima la historia en puntos (1, 2, 3, 5, 8, 13 o 21). Rol: miembro. RN-04.</summary>
    /// <response code="409">RN-04: el valor no es Fibonacci.</response>
    [HttpPatch("{id:guid}/estimacion")]
    [ProducesResponseType<HistoriaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Estimar(Guid id, [FromBody] EstimarHistoriaCommand comando, CancellationToken ct)
    {
        return Ok(await _mediator.Send(comando with { HistoriaId = id }, ct));
    }

    /// <summary>Mueve la historia de columna en el tablero del sprint activo. Rol: miembro.</summary>
    /// <response code="409">RN-07: a Hecho solo desde En revisión y con todos los criterios cumplidos; o la historia no está en un sprint activo.</response>
    [HttpPatch("{id:guid}/estado")]
    [ProducesResponseType<HistoriaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CambiarEstado(Guid id, [FromBody] CambiarEstadoHistoriaCommand comando, CancellationToken ct)
    {
        return Ok(await _mediator.Send(comando with { HistoriaId = id }, ct));
    }

    /// <summary>Asigna un responsable del proyecto, o lo quita con <c>usuarioId: null</c>. Rol: miembro.</summary>
    /// <response code="409">El usuario no es miembro del proyecto.</response>
    [HttpPatch("{id:guid}/asignacion")]
    [ProducesResponseType<HistoriaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Asignar(Guid id, [FromBody] AsignarHistoriaCommand comando, CancellationToken ct)
    {
        return Ok(await _mediator.Send(comando with { HistoriaId = id }, ct));
    }

    /// <summary>Agrega un criterio Dado / Cuando / Entonces. Rol: Product Owner.</summary>
    [HttpPost("{id:guid}/criterios")]
    [ProducesResponseType<CriterioDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AgregarCriterio(Guid id, [FromBody] AgregarCriterioCommand comando, CancellationToken ct)
    {
        var criterio = await _mediator.Send(comando with { HistoriaId = id }, ct);
        return CreatedAtAction(nameof(Obtener), new { id }, criterio);
    }
}
