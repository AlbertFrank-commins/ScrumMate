using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScrumMate.Application.Features.Auth;

namespace ScrumMate.Api.Controllers;

/// <summary>Registro, inicio de sesión y datos del usuario autenticado.</summary>
[ApiController]
[Authorize]
[Route("api/v1/auth")]
[Produces("application/json")]
public sealed class AuthController : ControllerBase
{
    private readonly ISender _mediator;

    public AuthController(ISender mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Crea una cuenta nueva. Público.</summary>
    /// <response code="201">Cuenta creada.</response>
    /// <response code="400">Datos inválidos (correo, contraseña de al menos 8 caracteres con letra y número).</response>
    /// <response code="409">Ya existe una cuenta con ese correo.</response>
    [HttpPost("registro")]
    [AllowAnonymous]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarUsuarioCommand comando, CancellationToken ct)
    {
        var usuario = await _mediator.Send(comando, ct);
        return CreatedAtAction(nameof(ObtenerYo), usuario);
    }

    /// <summary>Inicia sesión y devuelve el token JWT. Público.</summary>
    /// <response code="200">Sesión iniciada; usar el token en Authorization: Bearer.</response>
    /// <response code="401">Correo o contraseña incorrectos.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<SesionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> IniciarSesion([FromBody] IniciarSesionCommand comando, CancellationToken ct)
    {
        return Ok(await _mediator.Send(comando, ct));
    }

    /// <summary>Devuelve el usuario del token actual.</summary>
    /// <response code="200">Usuario autenticado.</response>
    /// <response code="401">Sin token o token vencido.</response>
    [HttpGet("yo")]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerYo(CancellationToken ct)
    {
        return Ok(await _mediator.Send(new ObtenerUsuarioActualQuery(), ct));
    }
}
