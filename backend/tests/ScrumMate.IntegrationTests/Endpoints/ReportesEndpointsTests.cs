using System.Net;
using ScrumMate.IntegrationTests.Soporte;

namespace ScrumMate.IntegrationTests.Endpoints;

[Collection(ColeccionApi.Nombre)]
public class ReportesEndpointsTests
{
    private readonly ApiFactory _factory;

    public ReportesEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Burndown_VelocidadYResumen_ReflejanLoTerminado()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);
        var hecha = await Escenario.CrearHistoriaAsync(equipo, "Hecha", 5);
        var pendiente = await Escenario.CrearHistoriaAsync(equipo, "Pendiente", 3);
        await Escenario.CrearHistoriaAsync(equipo, "En el backlog");
        var sprint = await Escenario.CrearSprintAsync(equipo);
        foreach (var h in new[] { hecha, pendiente })
        {
            await Escenario.Esperar(await equipo.Sm.Http.PostAsync($"/api/v1/sprints/{sprint}/historias/{h}", null), HttpStatusCode.NoContent);
        }

        await Escenario.Esperar(await equipo.Sm.Http.PostAsync($"/api/v1/sprints/{sprint}/iniciar", null), HttpStatusCode.NoContent);
        await Escenario.Esperar(await Escenario.MoverAsync(equipo.Dev, hecha, "EnRevision"), HttpStatusCode.OK);
        await Escenario.Esperar(await Escenario.MoverAsync(equipo.Dev, hecha, "Hecho"), HttpStatusCode.OK);

        var burndown = await Escenario.Leer(await equipo.Dev.Http.GetAsync($"/api/v1/sprints/{sprint}/burndown"), HttpStatusCode.OK);
        burndown.GetProperty("puntosTotales").GetInt32().Should().Be(8);
        var puntos = burndown.GetProperty("puntos").EnumerateArray().ToList();
        puntos.Should().HaveCount(14);
        puntos[0].GetProperty("puntosRestantes").GetInt32().Should().Be(3, "hoy se terminó la historia de 5 puntos");
        puntos[^1].GetProperty("puntosRestantes").ValueKind.Should().Be(System.Text.Json.JsonValueKind.Null, "es un día futuro");

        var resumen = await Escenario.Leer(await equipo.Dev.Http.GetAsync($"/api/v1/proyectos/{equipo.ProyectoId}/resumen-estados"), HttpStatusCode.OK);
        resumen.GetProperty("hecho").GetInt32().Should().Be(1);
        resumen.GetProperty("porHacer").GetInt32().Should().Be(2);
        resumen.GetProperty("total").GetInt32().Should().Be(3);

        await Escenario.Esperar(await equipo.Sm.Http.PostAsync($"/api/v1/sprints/{sprint}/cerrar", null), HttpStatusCode.NoContent);
        var velocidad = await Escenario.Leer(await equipo.Dev.Http.GetAsync($"/api/v1/proyectos/{equipo.ProyectoId}/velocidad"), HttpStatusCode.OK);
        var fila = velocidad.EnumerateArray().Should().ContainSingle().Subject;
        fila.GetProperty("comprometidos").GetInt32().Should().Be(8);
        fila.GetProperty("completados").GetInt32().Should().Be(5);
    }
}
