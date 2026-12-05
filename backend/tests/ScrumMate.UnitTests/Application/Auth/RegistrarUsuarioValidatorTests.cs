using ScrumMate.Application.Features.Auth;

namespace ScrumMate.UnitTests.Application.Auth;

public class RegistrarUsuarioValidatorTests
{
    private readonly RegistrarUsuarioValidator _validador = new();

    [Fact]
    public void DatosCorrectos_EsValido()
    {
        _validador.Validate(new RegistrarUsuarioCommand("Albert", "albert@scrummate.dev", "Secreta123"))
            .IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("corta1")]       // menos de 8
    [InlineData("soloLetras")]   // sin número
    [InlineData("12345678")]     // sin letra
    public void ContrasenaDebil_EsInvalida(string password)
    {
        var resultado = _validador.Validate(new RegistrarUsuarioCommand("Albert", "albert@scrummate.dev", password));

        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.PropertyName == nameof(RegistrarUsuarioCommand.Password));
    }

    [Fact]
    public void CorreoInvalido_EsInvalido()
    {
        _validador.Validate(new RegistrarUsuarioCommand("Albert", "no-es-correo", "Secreta123"))
            .Errors.Should().Contain(e => e.PropertyName == nameof(RegistrarUsuarioCommand.Email));
    }
}
