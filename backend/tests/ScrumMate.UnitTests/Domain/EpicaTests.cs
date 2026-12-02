using ScrumMate.Domain.Entities;

namespace ScrumMate.UnitTests.Domain;

public class EpicaTests
{
    [Fact]
    public void Crear_SinColor_UsaElColorPorDefecto()
    {
        Epica.Crear(Guid.NewGuid(), "Autenticación", null, null).Color.Should().Be(Epica.ColorPorDefecto);
    }

    [Fact]
    public void Crear_ColorEnMinusculas_LoNormaliza()
    {
        Epica.Crear(Guid.NewGuid(), "IA", null, "#7e22ce").Color.Should().Be("#7E22CE");
    }

    [Theory]
    [InlineData("rojo")]
    [InlineData("#12345")]
    [InlineData("7E22CE")]
    public void Crear_ColorInvalido_Lanza(string color)
    {
        var accion = () => Epica.Crear(Guid.NewGuid(), "IA", null, color);

        accion.Should().Throw<ArgumentException>();
    }
}
