using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Application.Features.Proyectos;
using ScrumMate.Application.Features.Reportes;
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

    /// <summary>Épicas del proyecto. Rol: miembro.</summary>
    [HttpGet("{id:guid}/epicas")]
    [ProducesResponseType<IReadOnlyList<EpicaDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarEpicas(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ListarEpicasQuery(id), ct));
    }

    /// <summary>Crea una épica. Rol: Product Owner (RN-02).</summary>
    [HttpPost("{id:guid}/epicas")]
    [ProducesResponseType<EpicaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CrearEpica(Guid id, [FromBody] CrearEpicaCommand comando, CancellationToken ct)
    {
        var epica = await _mediator.Send(comando with { ProyectoId = id }, ct);
        return CreatedAtAction(nameof(ListarEpicas), new { id }, epica);
    }

    /// <summary>Historias del proyecto en el orden del backlog. Rol: miembro.</summary>
    [HttpGet("{id:guid}/historias")]
    [ProducesResponseType<IReadOnlyList<HistoriaDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerBacklog(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ObtenerBacklogQuery(id), ct));
    }

    /// <summary>Crea una historia al final del backlog. Rol: Product Owner (RN-02).</summary>
    /// <response code="404">La épica indicada no existe en este proyecto.</response>
    [HttpPost("{id:guid}/historias")]
    [ProducesResponseType<HistoriaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CrearHistoria(Guid id, [FromBody] CrearHistoriaCommand comando, CancellationToken ct)
    {
        var historia = await _mediator.Send(comando with { ProyectoId = id }, ct);
        return Created($"/api/v1/historias/{historia.Id}", historia);
    }

    /// <summary>Guarda el orden del backlog: enviar todas las historias en el orden deseado. Rol: Product Owner (RN-02).</summary>
    /// <response code="409">La lista no coincide con las historias del proyecto.</response>
    [HttpPut("{id:guid}/backlog/orden")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ReordenarBacklog(Guid id, [FromBody] ReordenarBacklogCommand comando, CancellationToken ct)
    {
        await _mediator.Send(comando with { ProyectoId = id }, ct);
        return NoContent();
    }

    /// <summary>Sprints del proyecto, del más antiguo al más reciente. Rol: miembro.</summary>
    [HttpGet("{id:guid}/sprints")]
    [ProducesResponseType<IReadOnlyList<SprintDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarSprints(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ListarSprintsQuery(id), ct));
    }

    /// <summary>Crea un sprint planificado. Rol: Scrum Master (RN-03).</summary>
    /// <response code="201">Sprint creado; devuelve su id.</response>
    /// <response code="409">RN-08: fechas inválidas o duración fuera de 1 a 4 semanas.</response>
    [HttpPost("{id:guid}/sprints")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CrearSprint(Guid id, [FromBody] CrearSprintCommand comando, CancellationToken ct)
    {
        var sprintId = await _mediator.Send(comando with { ProyectoId = id }, ct);
        return Created($"/api/v1/sprints/{sprintId}", new { id = sprintId });
    }

    /// <summary>Velocidad: puntos comprometidos y completados de cada sprint cerrado. Rol: miembro.</summary>
    [HttpGet("{id:guid}/velocidad")]
    [ProducesResponseType<IReadOnlyList<VelocidadDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ObtenerVelocidad(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ObtenerVelocidadQuery(id), ct));
    }

    /// <summary>Cantidad de historias del proyecto por estado. Rol: miembro.</summary>
    [HttpGet("{id:guid}/resumen-estados")]
    [ProducesResponseType<ResumenEstadosDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ObtenerResumenEstados(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ObtenerResumenEstadosQuery(id), ct));
    }
}
