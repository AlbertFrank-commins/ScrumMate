using System.IdentityModel.Tokens.Jwt;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Api.Services;

/// <summary>Lee el claim "sub" del JWT del request actual.</summary>
public sealed class UsuarioActual : IUsuarioActual
{
    private readonly IHttpContextAccessor _accessor;

    public UsuarioActual(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public Guid Id
    {
        get
        {
            var sub = _accessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            return Guid.TryParse(sub, out var id)
                ? id
                : throw new CredencialesInvalidasException();
        }
    }

    public bool EstaAutenticado => _accessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
}
