using System.Net;
using System.Net.Http.Json;
using ScrumMate.IntegrationTests.Soporte;

namespace ScrumMate.IntegrationTests.Endpoints;

[Collection(ColeccionApi.Nombre)]
public class KanbanEndpointsTests
{
    private readonly ApiFactory _factory;

    public KanbanEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<(Equipo Equipo, Guid Sprint, Guid Historia, Guid Criterio)> SprintActivoConHistoriaAsync()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);
        var historia = await Escenario.CrearHistoriaAsync(equipo, "Login", 5);
        var criterio = await Escenario.Leer(await equipo.Po.Http.PostAsJsonAsync($"/api/v1/historias/{historia}/criterios",
            new { dado = "credenciales válidas", cuando = "pulso Entrar", entonces = "veo mis proyectos" }), HttpStatusCode.Created);
        var sprint = await Escenario.CrearSprintAsync(equipo);
        await Escenario.Esperar(await equipo.Sm.Http.PostAsync($"/api/v1/sprints/{sprint}/historias/{historia}", null), HttpStatusCode.NoContent);
        await Escenario.Esperar(await equipo.Sm.Http.PostAsync($"/api/v1/sprints/{sprint}/iniciar", null), HttpStatusCode.NoContent);
        return (equipo, sprint, historia, criterio.GetProperty("id").GetGuid());
    }

    [Fact]
    public async Task RN07_SoloPasaAHechoDesdeRevisionYConCriteriosCumplidos()
    {
        var (equipo, _, historia, criterio) = await SprintActivoConHistoriaAsync();

        await Escenario.EsperarRegla(await Escenario.MoverAsync(equipo.Dev, historia, "Hecho"), "RN-07");

        await Escenario.Esperar(await Escenario.MoverAsync(equipo.Dev, historia, "EnRevision"), HttpStatusCode.OK);
        await Escenario.EsperarRegla(await Escenario.MoverAsync(equipo.Dev, historia, "Hecho"), "RN-07");

        await Escenario.Esperar(await equipo.Dev.Http.PatchAsJsonAsync($"/api/v1/criterios/{criterio}", new { cumplido = true }), HttpStatusCode.OK);
        var hecha = await Escenario.Leer(await Escenario.MoverAsync(equipo.Dev, historia, "Hecho"), HttpStatusCode.OK);

        hecha.GetProperty("estado").GetString().Should().Be("Hecho");
    }

    [Fact]
    public async Task Tablero_TieneCuatroColumnasConLasHistoriasYSusPuntos()
    {
        var (equipo, sprint, historia, _) = await SprintActivoConHistoriaAsync();
        await Escenario.Esperar(await Escenario.MoverAsync(equipo.Dev, historia, "EnProgreso"), HttpStatusCode.OK);

        var tablero = await Escenario.Leer(await equipo.Dev.Http.GetAsync($"/api/v1/sprints/{sprint}/tablero"), HttpStatusCode.OK);

        var columnas = tablero.GetProperty("columnas").EnumerateArray().ToList();
        columnas.Select(c => c.GetProperty("estado").GetString()).Should().Equal("PorHacer", "EnProgreso", "EnRevision", "Hecho");
        columnas[1].GetProperty("puntos").GetInt32().Should().Be(5);
        columnas[1].GetProperty("historias").EnumerateArray().Should().ContainSingle();
    }

    [Fact]
    public async Task Asignar_AUnUsuarioQueNoEsMiembro_Devuelve409()
    {
        var (equipo, _, historia, _) = await SprintActivoConHistoriaAsync();
        var ajeno = await Escenario.RegistrarAsync(_factory, "Ajeno");

        var respuesta = await equipo.Sm.Http.PatchAsJsonAsync($"/api/v1/historias/{historia}/asignacion", new { usuarioId = ajeno.Id });

        await Escenario.EsperarRegla(respuesta, "ASIGNADO-NO-MIEMBRO");
    }
}
