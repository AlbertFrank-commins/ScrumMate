using Moq;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Auth;
using ScrumMate.Domain.Entities;

namespace ScrumMate.UnitTests.Application.Auth;

public class RegistrarUsuarioHandlerTests
{
    private readonly Mock<IUsuarioRepository> _usuarios = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private RegistrarUsuarioHandler CrearHandler() => new(_usuarios.Object, _hasher.Object, _unitOfWork.Object);

    [Fact]
    public async Task Handle_CorreoNuevo_GuardaUsuarioConHash()
    {
        _hasher.Setup(h => h.Hash("Secreta123")).Returns("hash-bcrypt");
        Usuario? guardado = null;
        _usuarios.Setup(r => r.AgregarAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()))
            .Callback<Usuario, CancellationToken>((u, _) => guardado = u)
            .Returns(Task.CompletedTask);

        var resultado = await CrearHandler().Handle(
            new RegistrarUsuarioCommand("Albert", "Albert@ScrumMate.dev", "Secreta123"), CancellationToken.None);

        resultado.Email.Should().Be("albert@scrummate.dev");
        guardado.Should().NotBeNull();
        guardado!.PasswordHash.Should().Be("hash-bcrypt");
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CorreoRepetido_LanzaConflicto()
    {
        _usuarios.Setup(r => r.ExisteEmailAsync("albert@scrummate.dev", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var accion = () => CrearHandler().Handle(
            new RegistrarUsuarioCommand("Albert", "albert@scrummate.dev", "Secreta123"), CancellationToken.None);

        await accion.Should().ThrowAsync<ConflictoException>();
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
