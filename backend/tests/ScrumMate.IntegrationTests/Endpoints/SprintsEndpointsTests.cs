using System.Net;
using System.Net.Http.Json;
using ScrumMate.IntegrationTests.Soporte;

namespace ScrumMate.IntegrationTests.Endpoints;

[Collection(ColeccionApi.Nombre)]
public class SprintsEndpointsTests
{
    private readonly ApiFactory _factory;

    public SprintsEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task IniciarSegundoSprint_Devuelve409()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);
        var primero = await Escenario.CrearSprintAsync(equipo, "Sprint 1");
        var segundo = await Escenario.CrearSprintAsync(equipo, "Sprint 2", empiezaEn: 14);
        await Escenario.Esperar(await equipo.Sm.Http.PostAsync($"/api/v1/sprints/{primero}/iniciar", null), HttpStatusCode.NoContent);

        var respuesta = await equipo.Sm.Http.PostAsync($"/api/v1/sprints/{segundo}/iniciar", null);

        await Escenario.EsperarRegla(respuesta, "RN-01");
    }

    [Fact]
    public async Task RN03_ElProductOwnerNoCreaSprints_Devuelve403()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);

        var respuesta = await equipo.Po.Http.PostAsJsonAsync($"/api/v1/proyectos/{equipo.ProyectoId}/sprints",
            new { nombre = "Sprint", fechaInicio = hoy, fechaFin = hoy.AddDays(13) });

        respuesta.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task RN05_HistoriaSinPuntos_Devuelve409()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);
        var historia = await Escenario.CrearHistoriaAsync(equipo, "Sin estimar");
        var sprint = await Escenario.CrearSprintAsync(equipo);

        var respuesta = await equipo.Sm.Http.PostAsync($"/api/v1/sprints/{sprint}/historias/{historia}", null);

        await Escenario.EsperarRegla(respuesta, "RN-05");
    }

    [Fact]
    public async Task RN08_SprintDeMasDeCuatroSemanas_Devuelve409()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);

        var respuesta = await equipo.Sm.Http.PostAsJsonAsync($"/api/v1/proyectos/{equipo.ProyectoId}/sprints",
            new { nombre = "Muy largo", fechaInicio = hoy, fechaFin = hoy.AddDays(29) });

        await Escenario.EsperarRegla(respuesta, "RN-08");
    }

    [Fact]
    public async Task RN06_CerrarConHistoriaEnRevision_Devuelve409_YAlCerrarLoPendienteVuelveAlBacklog()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);
        var hecha = await Escenario.CrearHistoriaAsync(equipo, "Hecha", 5);
        var pendiente = await Escenario.CrearHistoriaAsync(equipo, "Pendiente", 3);
        var sprint = await Escenario.CrearSprintAsync(equipo);
        foreach (var h in new[] { hecha, pendiente })
        {
            await Escenario.Esperar(await equipo.Sm.Http.PostAsync($"/api/v1/sprints/{sprint}/historias/{h}", null), HttpStatusCode.NoContent);
        }

        await Escenario.Esperar(await equipo.Sm.Http.PostAsync($"/api/v1/sprints/{sprint}/iniciar", null), HttpStatusCode.NoContent);
        await Escenario.Esperar(await Escenario.MoverAsync(equipo.Dev, hecha, "EnRevision"), HttpStatusCode.OK);

        await Escenario.EsperarRegla(await equipo.Sm.Http.PostAsync($"/api/v1/sprints/{sprint}/cerrar", null), "RN-06");

        await Escenario.Esperar(await Escenario.MoverAsync(equipo.Dev, hecha, "Hecho"), HttpStatusCode.OK);
        await Escenario.Esperar(await equipo.Sm.Http.PostAsync($"/api/v1/sprints/{sprint}/cerrar", null), HttpStatusCode.NoContent);

        var devuelta = (await Escenario.Leer(await equipo.Dev.Http.GetAsync($"/api/v1/historias/{pendiente}"), HttpStatusCode.OK)).GetProperty("historia");
        devuelta.GetProperty("sprintId").ValueKind.Should().Be(System.Text.Json.JsonValueKind.Null);
        devuelta.GetProperty("estado").GetString().Should().Be("PorHacer");

        var cerrado = await Escenario.Leer(await equipo.Dev.Http.GetAsync($"/api/v1/sprints/{sprint}"), HttpStatusCode.OK);
        cerrado.GetProperty("estado").GetString().Should().Be("Cerrado");
        cerrado.GetProperty("puntosComprometidos").GetInt32().Should().Be(8, "se guardan los puntos que había al cerrar");
        cerrado.GetProperty("puntosCompletados").GetInt32().Should().Be(5);
    }
}
