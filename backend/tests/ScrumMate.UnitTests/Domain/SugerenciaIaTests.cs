using ScrumMate.Domain.Common;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Domain;

public class SugerenciaIaTests
{
    private static SugerenciaIa Nueva(TipoSugerencia tipo = TipoSugerencia.Historias) =>
        SugerenciaIa.Crear(Guid.NewGuid(), Guid.NewGuid(), tipo, null, " idea ", "{\"historias\":[]}", "qwen2.5:3b", 1200);

    [Fact]
    public void Crear_QuedaPendiente()
    {
        var sugerencia = Nueva();

        sugerencia.Aceptada.Should().BeNull();
        sugerencia.Entrada.Should().Be("idea");
        sugerencia.Modelo.Should().Be("qwen2.5:3b");
    }

    [Fact]
    public void Aceptar_ConVersionEditada_GuardaLaEditada()
    {
        var sugerencia = Nueva();

        sugerencia.Aceptar("{\"historias\":[{\"titulo\":\"x\"}]}");

        sugerencia.Aceptada.Should().BeTrue();
        sugerencia.SalidaJson.Should().Contain("\"x\"");
    }

    [Fact]
    public void Aceptar_DosVeces_LanzaRN10()
    {
        var sugerencia = Nueva();
        sugerencia.Aceptar(null);

        var accion = () => sugerencia.Aceptar(null);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be(ReglasNegocio.SugerenciaRequiereAceptacion);
    }

    [Fact]
    public void Aceptar_TrasRechazar_LanzaRN10()
    {
        var sugerencia = Nueva();
        sugerencia.Rechazar();

        var accion = () => sugerencia.Aceptar(null);

        accion.Should().Throw<ReglaNegocioException>().WithMessage("*rechazada*");
        sugerencia.Aceptada.Should().BeFalse();
    }

    [Theory]
    [InlineData(TipoSugerencia.ResumenSprint)]
    [InlineData(TipoSugerencia.Chat)]
    public void Aceptar_SugerenciaInformativa_Lanza(TipoSugerencia tipo)
    {
        var accion = () => Nueva(tipo).Aceptar(null);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be("SUGERENCIA-NO-ACEPTABLE");
    }
}
