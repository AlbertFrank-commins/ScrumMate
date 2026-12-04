using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Application.Features.Kanban;

namespace ScrumMate.Api.Controllers;

/// <summary>Los controllers no tienen lógica: solo envían el command o query a MediatR.</summary>
[ApiController]
[Authorize]
[Route("api/v1/criterios")]
[Produces("application/json")]
public sealed class CriteriosController : ControllerBase
{
    private readonly ISender _mediator;

    public CriteriosController(ISender mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Marca un criterio como cumplido o no. Rol: miembro.</summary>
    /// <response code="409">RN-07: no se desmarca un criterio de una historia en Hecho.</response>
    [HttpPatch("{id:guid}")]
    [ProducesResponseType<CriterioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Marcar(Guid id, [FromBody] MarcarCriterioCommand comando, CancellationToken ct)
    {
        return Ok(await _mediator.Send(comando with { CriterioId = id }, ct));
    }
}
