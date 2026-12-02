using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using ScrumMate.Domain.Entities;
using ScrumMate.Infrastructure.Auth;

namespace ScrumMate.UnitTests.Infrastructure.Auth;

public class JwtServiceTests
{
    private static JwtService Crear(string secret = "clave-de-pruebas-con-mas-de-32-caracteres") =>
        new(Options.Create(new JwtOptions { Secret = secret, ExpiracionMinutos = 60 }));

    [Fact]
    public void GenerarToken_IncluyeIdCorreoYNombre()
    {
        var usuario = Usuario.Crear("Albert", "albert@scrummate.dev", "hash");

        var token = Crear().GenerarToken(usuario);
        var leido = new JwtSecurityTokenHandler().ReadJwtToken(token.Valor);

        leido.Subject.Should().Be(usuario.Id.ToString());
        leido.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.Email && c.Value == "albert@scrummate.dev");
        leido.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.Name && c.Value == "Albert");
        token.ExpiraEn.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(60), TimeSpan.FromMinutes(1));
    }

    [Fact]
    public void Constructor_SecretCorto_Lanza()
    {
        var accion = () => Crear("corto");

        accion.Should().Throw<InvalidOperationException>();
    }
}
