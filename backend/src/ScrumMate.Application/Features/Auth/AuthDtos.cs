namespace ScrumMate.Application.Features.Auth;

public sealed record UsuarioDto(Guid Id, string Nombre, string Email);

/// <param name="Token">JWT para la cabecera Authorization: Bearer.</param>
/// <param name="ExpiraEn">Fecha UTC en que vence el token.</param>
public sealed record SesionDto(string Token, DateTime ExpiraEn, UsuarioDto Usuario);
