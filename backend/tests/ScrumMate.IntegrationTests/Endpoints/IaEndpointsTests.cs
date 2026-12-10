using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ScrumMate.IntegrationTests.Fakes;
using ScrumMate.IntegrationTests.Soporte;

namespace ScrumMate.IntegrationTests.Endpoints;

[Collection(ColeccionApi.Nombre)]
public class IaEndpointsTests
{
    private readonly ApiFactory _factory;

    public IaEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private static async Task<JsonElement> BacklogAsync(Equipo equipo) =>
        await Escenario.Leer(await equipo.Dev.Http.GetAsync($"/api/v1/proyectos/{equipo.ProyectoId}/historias"), HttpStatusCode.OK);

    [Fact]
    public async Task RN10_GenerarNoCreaNada_AceptarCrea_YNoSeAceptaDosVeces()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);

        var sugerencia = await Escenario.Leer(await equipo.Po.Http.PostAsJsonAsync($"/api/v1/proyectos/{equipo.ProyectoId}/ia/historias",
            new { idea = "Quiero detectar historias bloqueadas en el tablero" }), HttpStatusCode.OK);
        sugerencia.GetProperty("historias").GetArrayLength().Should().Be(3);
        (await BacklogAsync(equipo)).GetArrayLength().Should().Be(0, "RN-10: sugerir no es guardar");

        var id = sugerencia.GetProperty("sugerenciaId").GetGuid();
        var aceptada = await Escenario.Leer(await equipo.Po.Http.PostAsJsonAsync($"/api/v1/ia/sugerencias/{id}/aceptar", new { }), HttpStatusCode.OK);
        aceptada.GetProperty("idsCreados").GetArrayLength().Should().Be(3);
        (await BacklogAsync(equipo)).GetArrayLength().Should().Be(3);

        await Escenario.EsperarRegla(await equipo.Po.Http.PostAsJsonAsync($"/api/v1/ia/sugerencias/{id}/aceptar", new { }), "RN-10");
        (await BacklogAsync(equipo)).GetArrayLength().Should().Be(3, "no se duplica nada");
    }

    [Fact]
    public async Task Estimacion_AlAceptarSeAplicaALaHistoria()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);
        var historia = await Escenario.CrearHistoriaAsync(equipo, "Login");

        var sugerencia = await Escenario.Leer(await equipo.Dev.Http.PostAsync($"/api/v1/historias/{historia}/ia/estimacion", null), HttpStatusCode.OK);
        sugerencia.GetProperty("puntos").GetInt32().Should().Be(5);

        var id = sugerencia.GetProperty("sugerenciaId").GetGuid();
        await Escenario.Esperar(await equipo.Dev.Http.PostAsJsonAsync($"/api/v1/ia/sugerencias/{id}/aceptar", new { }), HttpStatusCode.OK);

        var detalle = await Escenario.Leer(await equipo.Dev.Http.GetAsync($"/api/v1/historias/{historia}"), HttpStatusCode.OK);
        detalle.GetProperty("historia").GetProperty("puntos").GetInt32().Should().Be(5);
    }

    [Fact]
    public async Task Chat_RespondeEnStreamingYTerminaConDone()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);

        var respuesta = await equipo.Dev.Http.PostAsJsonAsync($"/api/v1/proyectos/{equipo.ProyectoId}/ia/chat", new { pregunta = "¿Cómo va el sprint?" });

        respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
        respuesta.Content.Headers.ContentType!.MediaType.Should().Be("text/event-stream");
        var eventos = (await respuesta.Content.ReadAsStringAsync()).Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(e => e.Should().StartWith("data: ").And.Subject[6..])
            .ToList();
        eventos[^1].Should().Be("[DONE]");
        eventos.SkipLast(1).Select(e => JsonSerializer.Deserialize<string>(e)).Should().Equal(FakeLlmProvider.FragmentosChat);
    }

    [Fact]
    public async Task RespuestaInvalidaDelModelo_TrasElReintento_Devuelve502()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);
        _factory.Llm.Encolar("No sé responder a eso.", "{ \"historias\": [] }");

        var respuesta = await equipo.Po.Http.PostAsJsonAsync($"/api/v1/proyectos/{equipo.ProyectoId}/ia/historias",
            new { idea = "Quiero detectar historias bloqueadas en el tablero" });

        respuesta.StatusCode.Should().Be(HttpStatusCode.BadGateway);
        (await BacklogAsync(equipo)).GetArrayLength().Should().Be(0);
    }
}
