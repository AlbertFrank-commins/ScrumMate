using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.IA;
using ScrumMate.Application.IA.Modelos;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Ia;

public class LlmRespuestaValidatorTests
{
    private readonly LlmRespuestaValidator _validador = new();

    [Fact]
    public void Validar_JsonMalFormado_Lanza()
    {
        var accion = () => _validador.Validar<RespuestaEstimacion>("{ \"puntos\": 5, \"justificacion\": ");

        accion.Should().Throw<RespuestaIaInvalidaException>();
    }

    [Fact]
    public void Validar_JsonValido_DevuelveObjeto()
    {
        var resultado = _validador.Validar<RespuestaEstimacion>("{ \"puntos\": 5, \"justificacion\": \"Es un formulario simple.\" }");

        resultado.Should().Be(new RespuestaEstimacion(5, "Es un formulario simple."));
    }

    [Fact]
    public void Validar_JsonEnvueltoEnMarkdownYConTexto_LoExtrae()
    {
        const string respuesta = "Claro, aquí tienes:\n```json\n{ \"Criterios\": [ { \"DADO\": \"un usuario\", \"cuando\": \"entra\", \"entonces\": \"ve su panel\" } ] }\n```\nEspero que ayude.";

        var resultado = _validador.Validar<RespuestaCriterios>(respuesta);

        resultado.Criterios.Should().ContainSingle().Which.Dado.Should().Be("un usuario");
    }

    [Fact]
    public void Validar_PrioridadComoTexto_LaConvierte()
    {
        const string json = "{ \"historias\": [ { \"titulo\": \"Login\", \"comoUn\": \"usuario\", \"quiero\": \"entrar\", \"para\": \"ver mis proyectos\", \"prioridad\": \"Alta\" } ] }";

        var resultado = _validador.Validar<RespuestaHistorias>(json);

        resultado.Historias[0].Prioridad.Should().Be(Prioridad.Alta);
    }

    [Fact]
    public void Validar_PrioridadInexistente_Falla()
    {
        const string json = "{ \"historias\": [ { \"titulo\": \"Login\", \"comoUn\": \"usuario\", \"quiero\": \"entrar\", \"para\": \"ver\", \"prioridad\": \"Urgente\" } ] }";

        _validador.IntentarValidar<RespuestaHistorias>(json, out _, out var error).Should().BeFalse();
        error.Should().Contain("formato");
    }

    [Fact]
    public void Validar_CampoAnidadoVacio_IndicaCual()
    {
        const string json = "{ \"criterios\": [ { \"dado\": \"a\", \"cuando\": \"b\", \"entonces\": \"c\" }, { \"dado\": \"a\", \"cuando\": \"\", \"entonces\": \"c\" } ] }";

        var ok = _validador.IntentarValidar<RespuestaCriterios>(json, out var resultado, out var error);

        ok.Should().BeFalse();
        resultado.Should().BeNull();
        error.Should().Be("El campo \"criterios[1].cuando\" está vacío.");
    }

    [Fact]
    public void Validar_ListaAusente_Falla()
    {
        var ok = _validador.IntentarValidar<RespuestaResumen>("{ \"avance\": \"bien\", \"riesgos\": [], \"recomendacion\": \"seguir\" }", out _, out var error);

        ok.Should().BeFalse();
        error.Should().Be("Falta el campo \"bloqueos\".");
    }

    [Fact]
    public void Validar_ListaVaciaEsValida()
    {
        var resultado = _validador.Validar<RespuestaResumen>("{ \"avance\": \"bien\", \"bloqueos\": [], \"riesgos\": [], \"recomendacion\": \"seguir\" }");

        resultado.Bloqueos.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("No sé responder a eso.")]
    public void Validar_SinJson_Falla(string respuesta)
    {
        _validador.IntentarValidar<RespuestaEstimacion>(respuesta, out _, out var error).Should().BeFalse();
        error.Should().Be("La respuesta no contiene un objeto JSON.");
    }

    [Fact]
    public void Validar_EstimacionSinJustificacion_EsValidaYSeCompletaAlNormalizar()
    {
        var respuesta = _validador.Validar<RespuestaEstimacion>("{ \"puntos\": 5, \"justificacion\": \"\" }");

        RespuestasIa.Normalizar(ref respuesta).Should().BeNull();

        respuesta.Puntos.Should().Be(5);
        respuesta.Justificacion.Should().Be(RespuestasIa.JustificacionPorDefecto);
    }
}
