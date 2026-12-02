using ScrumMate.Domain.Entities;

namespace ScrumMate.UnitTests.Domain;

public class UsuarioTests
{
    [Fact]
    public void Crear_NormalizaElCorreoYQuitaEspacios()
    {
        var usuario = Usuario.Crear("  Albert  ", "  Albert@ScrumMate.DEV ", "hash");

        usuario.Nombre.Should().Be("Albert");
        usuario.Email.Should().Be("albert@scrummate.dev");
        usuario.Id.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData("", "a@b.com", "hash")]
    [InlineData("Albert", "", "hash")]
    [InlineData("Albert", "sin-arroba", "hash")]
    [InlineData("Albert", "a@b.com", "")]
    public void Crear_ConDatosInvalidos_Lanza(string nombre, string email, string hash)
    {
        var accion = () => Usuario.Crear(nombre, email, hash);

        accion.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CambiarNombre_MasDe100Caracteres_Lanza()
    {
        var usuario = Usuario.Crear("Albert", "a@b.com", "hash");

        var accion = () => usuario.CambiarNombre(new string('x', 101));

        accion.Should().Throw<ArgumentException>();
    }
}
