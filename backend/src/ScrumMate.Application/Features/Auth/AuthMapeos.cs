using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.Features.Auth;

internal static class AuthMapeos
{
    public static UsuarioDto ADto(this Usuario usuario) => new(usuario.Id, usuario.Nombre, usuario.Email);
}
