using System.Net;
using System.Net.Http.Json;
using ScrumMate.IntegrationTests.Soporte;

namespace ScrumMate.IntegrationTests.Endpoints;

[Collection(ColeccionApi.Nombre)]
public class BacklogEndpointsTests
{
    private readonly ApiFactory _factory;

    public BacklogEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task RN02_UnDesarrolladorNoCreaHistorias_Devuelve403()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);

        var respuesta = await equipo.Dev.Http.PostAsJsonAsync($"/api/v1/proyectos/{equipo.ProyectoId}/historias",
            new { titulo = "No permitida", prioridad = "Media" });

        respuesta.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task RN04_PuntosFueraDeFibonacci_Devuelve409()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);
        var historia = await Escenario.CrearHistoriaAsync(equipo, "Login");

        var respuesta = await equipo.Dev.Http.PatchAsJsonAsync($"/api/v1/historias/{historia}/estimacion", new { puntos = 4 });

        await Escenario.EsperarRegla(respuesta, "RN-04");
    }

    [Fact]
    public async Task Criterio_SeGuardaYApareceEnLaHistoria()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);
        var historia = await Escenario.CrearHistoriaAsync(equipo, "Login");

        await Escenario.Esperar(await equipo.Po.Http.PostAsJsonAsync($"/api/v1/historias/{historia}/criterios",
            new { dado = "credenciales válidas", cuando = "pulso Entrar", entonces = "veo mis proyectos" }), HttpStatusCode.Created);

        var detalle = await Escenario.Leer(await equipo.Dev.Http.GetAsync($"/api/v1/historias/{historia}"), HttpStatusCode.OK);
        detalle.GetProperty("criterios").EnumerateArray().Should().ContainSingle()
            .Which.GetProperty("dado").GetString().Should().Be("credenciales válidas");
    }

    [Fact]
    public async Task Backlog_ListaLasHistoriasEnOrden()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);
        await Escenario.CrearHistoriaAsync(equipo, "Primera");
        await Escenario.CrearHistoriaAsync(equipo, "Segunda");

        var backlog = await Escenario.Leer(await equipo.Dev.Http.GetAsync($"/api/v1/proyectos/{equipo.ProyectoId}/historias"), HttpStatusCode.OK);

        backlog.EnumerateArray().Select(h => h.GetProperty("titulo").GetString()).Should().Equal("Primera", "Segunda");
    }
}
