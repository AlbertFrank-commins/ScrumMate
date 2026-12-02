using Moq;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Auth;
using ScrumMate.Domain.Entities;

namespace ScrumMate.UnitTests.Application.Auth;

public class IniciarSesionHandlerTests
{
    private readonly Mock<IUsuarioRepository> _usuarios = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtService> _jwt = new();
    private readonly Usuario _albert = Usuario.Crear("Albert", "albert@scrummate.dev", "hash");

    private IniciarSesionHandler CrearHandler() => new(_usuarios.Object, _hasher.Object, _jwt.Object);

    [Fact]
    public async Task Handle_CredencialesCorrectas_DevuelveToken()
    {
        var expira = DateTime.UtcNow.AddHours(8);
        _usuarios.Setup(r => r.ObtenerPorEmailAsync("albert@scrummate.dev", It.IsAny<CancellationToken>())).ReturnsAsync(_albert);
        _hasher.Setup(h => h.Verificar("Secreta123", "hash")).Returns(true);
        _jwt.Setup(j => j.GenerarToken(_albert)).Returns(new TokenGenerado("token-jwt", expira));

        var sesion = await CrearHandler().Handle(new IniciarSesionCommand("ALBERT@scrummate.dev", "Secreta123"), CancellationToken.None);

        sesion.Token.Should().Be("token-jwt");
        sesion.ExpiraEn.Should().Be(expira);
        sesion.Usuario.Id.Should().Be(_albert.Id);
    }

    [Fact]
    public async Task Handle_ContrasenaIncorrecta_LanzaCredencialesInvalidas()
    {
        _usuarios.Setup(r => r.ObtenerPorEmailAsync("albert@scrummate.dev", It.IsAny<CancellationToken>())).ReturnsAsync(_albert);
        _hasher.Setup(h => h.Verificar(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

        var accion = () => CrearHandler().Handle(new IniciarSesionCommand("albert@scrummate.dev", "otra"), CancellationToken.None);

        await accion.Should().ThrowAsync<CredencialesInvalidasException>();
    }

    [Fact]
    public async Task Handle_CorreoNoRegistrado_LanzaCredencialesInvalidas()
    {
        var accion = () => CrearHandler().Handle(new IniciarSesionCommand("nadie@scrummate.dev", "Secreta123"), CancellationToken.None);

        await accion.Should().ThrowAsync<CredencialesInvalidasException>();
        _jwt.Verify(j => j.GenerarToken(It.IsAny<Usuario>()), Times.Never);
    }
}
