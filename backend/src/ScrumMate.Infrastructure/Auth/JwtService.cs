using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Infrastructure.Auth;

public sealed class JwtService : IJwtService
{
    private readonly JwtOptions _options;
    private readonly SigningCredentials _credenciales;

    public JwtService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
        if (string.IsNullOrWhiteSpace(_options.Secret) || _options.Secret.Length < JwtOptions.LongitudMinimaSecret)
        {
            throw new InvalidOperationException(
                $"Jwt:Secret debe tener al menos {JwtOptions.LongitudMinimaSecret} caracteres. Configúralo en .env o appsettings.Development.json.");
        }

        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret));
        _credenciales = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256);
    }

    public TokenGenerado GenerarToken(Usuario usuario)
    {
        var expira = DateTime.UtcNow.AddMinutes(_options.ExpiracionMinutos);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
            new Claim(JwtRegisteredClaimNames.Name, usuario.Nombre),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expira,
            signingCredentials: _credenciales);

        return new TokenGenerado(new JwtSecurityTokenHandler().WriteToken(token), expira);
    }
}
