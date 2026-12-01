using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Application.Features.Proyectos;
using ScrumMate.Application.Features.Sprints;

namespace ScrumMate.Api.Controllers;

/// <summary>Los controllers no tienen lógica: solo envían el command o query a MediatR.</summary>
[ApiController]
[Authorize]
[Route("api/v1/proyectos")]
[Produces("application/json")]
public sealed class ProyectosController : ControllerBase
{
    private readonly ISender _mediator;

    public ProyectosController(ISender mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Proyectos donde el usuario es miembro, con su rol en cada uno.</summary>
    [HttpGet("")]
    [ProducesResponseType<IReadOnlyList<ProyectoResumenDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ListarMisProyectosQuery(), ct));
    }

    /// <summary>Crea un proyecto. El creador queda como Product Owner.</summary>
    /// <response code="201">Proyecto creado; devuelve su id.</response>
    [HttpPost("")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Crear([FromBody] CrearProyectoCommand comando, CancellationToken ct)
    {
        var id = await _mediator.Send(comando, ct);
        return CreatedAtAction(nameof(Obtener), new { id }, new { id });
    }

    /// <summary>Detalle del proyecto con sus miembros. Rol: miembro.</summary>
    /// <response code="403">No eres miembro del proyecto.</response>
    /// <response code="404">El proyecto no existe.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ProyectoDetalleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ObtenerProyectoQuery(id), ct));
    }

    /// <summary>Cambia nombre y descripción. Rol: Product Owner.</summary>
    /// <response code="204">Actualizado.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Actualizar(Guid id, [FromBody] ActualizarProyectoCommand comando, CancellationToken ct)
    {
        await _mediator.Send(comando with { ProyectoId = id }, ct);
        return NoContent();
    }

    /// <summary>Elimina el proyecto con todo su contenido. Rol: Product Owner.</summary>
    /// <response code="204">Eliminado.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new EliminarProyectoCommand(id), ct);
        return NoContent();
    }

    /// <summary>Agrega un miembro por correo (debe tener cuenta en ScrumMate). Rol: Product Owner.</summary>
    /// <response code="201">Miembro agregado.</response>
    /// <response code="404">No existe un usuario con ese correo.</response>
    /// <response code="409">El usuario ya es miembro.</response>
    [HttpPost("{id:guid}/miembros")]
    [ProducesResponseType<MiembroDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AgregarMiembro(Guid id, [FromBody] AgregarMiembroCommand comando, CancellationToken ct)
    {
        var miembro = await _mediator.Send(comando with { ProyectoId = id }, ct);
        return CreatedAtAction(nameof(Obtener), new { id }, miembro);
    }

    /// <summary>Cambia el rol de un miembro. Rol: Product Owner.</summary>
    /// <response code="204">Rol cambiado.</response>
    /// <response code="409">RN-09: el proyecto se quedaría sin Product Owner.</response>
    [HttpPut("{id:guid}/miembros/{usuarioId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CambiarRolMiembro(Guid id, Guid usuarioId, [FromBody] CambiarRolMiembroCommand comando, CancellationToken ct)
    {
        await _mediator.Send(comando with { ProyectoId = id, UsuarioId = usuarioId }, ct);
        return NoContent();
    }

    /// <summary>Quita un miembro. Rol: Product Owner, o el propio miembro para salir del proyecto.</summary>
    /// <response code="204">Miembro quitado.</response>
    /// <response code="409">RN-09: el proyecto se quedaría sin Product Owner.</response>
    [HttpDelete("{id:guid}/miembros/{usuarioId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> QuitarMiembro(Guid id, Guid usuarioId, CancellationToken ct)
    {
        await _mediator.Send(new QuitarMiembroCommand(id, usuarioId), ct);
        return NoContent();
    }

    /// <summary>ListarEpicasQuery. Rol: miembro.</summary>
    [HttpGet("{id:guid}/epicas")]
    public Task<IActionResult> ListarEpicas(Guid id, CancellationToken ct)
    {
        // TODO (Albert): return Ok(await _mediator.Send(..., ct));
        throw new NotImplementedException(nameof(ListarEpicas));
    }

    /// <summary>CrearEpicaCommand. Rol: PO.</summary>
    [HttpPost("{id:guid}/epicas")]
    public Task<IActionResult> CrearEpica(Guid id, [FromBody] CrearEpicaCommand comando, CancellationToken ct)
    {
        // TODO (Albert): return Ok(await _mediator.Send(..., ct));
        throw new NotImplementedException(nameof(CrearEpica));
    }

    /// <summary>ObtenerBacklogQuery. Rol: miembro.</summary>
    [HttpGet("{id:guid}/historias")]
    public Task<IActionResult> ObtenerBacklog(Guid id, CancellationToken ct)
    {
        // TODO (Albert): return Ok(await _mediator.Send(..., ct));
        throw new NotImplementedException(nameof(ObtenerBacklog));
    }

    /// <summary>CrearHistoriaCommand. Rol: PO (RN-02).</summary>
    [HttpPost("{id:guid}/historias")]
    public Task<IActionResult> CrearHistoria(Guid id, [FromBody] CrearHistoriaCommand comando, CancellationToken ct)
    {
        // TODO (Albert): return Ok(await _mediator.Send(..., ct));
        throw new NotImplementedException(nameof(CrearHistoria));
    }

    /// <summary>ReordenarBacklogCommand. Rol: PO (RN-02).</summary>
    [HttpPut("{id:guid}/backlog/orden")]
    public Task<IActionResult> ReordenarBacklog(Guid id, [FromBody] ReordenarBacklogCommand comando, CancellationToken ct)
    {
        // TODO (Albert): return Ok(await _mediator.Send(..., ct));
        throw new NotImplementedException(nameof(ReordenarBacklog));
    }

    /// <summary>ListarSprintsQuery. Rol: miembro.</summary>
    [HttpGet("{id:guid}/sprints")]
    public Task<IActionResult> ListarSprints(Guid id, CancellationToken ct)
    {
        // TODO (Albert): return Ok(await _mediator.Send(..., ct));
        throw new NotImplementedException(nameof(ListarSprints));
    }

    /// <summary>CrearSprintCommand. Rol: SM (RN-03).</summary>
    [HttpPost("{id:guid}/sprints")]
    public Task<IActionResult> CrearSprint(Guid id, [FromBody] CrearSprintCommand comando, CancellationToken ct)
    {
        // TODO (Albert): return Ok(await _mediator.Send(..., ct));
        throw new NotImplementedException(nameof(CrearSprint));
    }

    /// <summary>ObtenerVelocidadQuery. Rol: miembro.</summary>
    [HttpGet("{id:guid}/velocidad")]
    public Task<IActionResult> ObtenerVelocidad(Guid id, CancellationToken ct)
    {
        // TODO (Albert): return Ok(await _mediator.Send(..., ct));
        throw new NotImplementedException(nameof(ObtenerVelocidad));
    }

    /// <summary>ObtenerResumenEstadosQuery. Rol: miembro.</summary>
    [HttpGet("{id:guid}/resumen-estados")]
    public Task<IActionResult> ObtenerResumenEstados(Guid id, CancellationToken ct)
    {
        // TODO (Albert): return Ok(await _mediator.Send(..., ct));
        throw new NotImplementedException(nameof(ObtenerResumenEstados));
    }
}
