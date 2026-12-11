using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using ScrumMate.Infrastructure.Persistence;
using ScrumMate.IntegrationTests.Soporte;

namespace ScrumMate.IntegrationTests.Persistencia;

[Collection(ColeccionApi.Nombre)]
public class DbSeederTests
{
    private readonly ApiFactory _factory;

    public DbSeederTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<bool> SembrarAsync()
    {
        using var scope = _factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<DbSeeder>().SembrarAsync();
    }

    private async Task<HttpClient> EntrarAsync(string email)
    {
        var http = _factory.CreateClient();
        var sesion = await Escenario.Leer(await http.PostAsJsonAsync("/api/v1/auth/login",
            new { email, password = DbSeeder.PasswordDemo }), HttpStatusCode.OK);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sesion.GetProperty("token").GetString());
        return http;
    }

    [Fact]
    public async Task Sembrar_CreaLaDemoUnaSolaVez_YSeVeCompletaDesdeLaApi()
    {
        // Otra prueba de la colección puede haber sembrado antes: lo importante es que la segunda vez no hace nada.
        await SembrarAsync();
        (await SembrarAsync()).Should().BeFalse("si el usuario demo ya existe no se duplica nada");

        var po = await EntrarAsync(DbSeeder.EmailProductOwner);
        var proyectos = await Escenario.Leer(await po.GetAsync("/api/v1/proyectos"), HttpStatusCode.OK);
        var proyecto = proyectos.EnumerateArray().Should().ContainSingle(p => p.GetProperty("nombre").GetString() == DbSeeder.NombreProyecto).Subject;
        var proyectoId = proyecto.GetProperty("id").GetGuid();

        var detalle = await Escenario.Leer(await po.GetAsync($"/api/v1/proyectos/{proyectoId}"), HttpStatusCode.OK);
        detalle.GetProperty("miembros").GetArrayLength().Should().Be(3);

        var backlog = await Escenario.Leer(await po.GetAsync($"/api/v1/proyectos/{proyectoId}/historias"), HttpStatusCode.OK);
        backlog.GetArrayLength().Should().Be(11);

        var velocidad = await Escenario.Leer(await po.GetAsync($"/api/v1/proyectos/{proyectoId}/velocidad"), HttpStatusCode.OK);
        var cerrado = velocidad.EnumerateArray().Should().ContainSingle().Subject;
        cerrado.GetProperty("comprometidos").GetInt32().Should().Be(19);
        cerrado.GetProperty("completados").GetInt32().Should().Be(16);

        var resumen = await Escenario.Leer(await po.GetAsync($"/api/v1/proyectos/{proyectoId}/resumen-estados"), HttpStatusCode.OK);
        resumen.GetProperty("hecho").GetInt32().Should().Be(4);
        resumen.GetProperty("enRevision").GetInt32().Should().Be(1);
        resumen.GetProperty("enProgreso").GetInt32().Should().Be(1);
        resumen.GetProperty("porHacer").GetInt32().Should().Be(5);
    }

    [Fact]
    public async Task SprintActivo_TieneUnaHistoriaPorColumna_YBurndownConAvance()
    {
        await SembrarAsync();
        var dev = await EntrarAsync(DbSeeder.EmailDesarrollador);
        var proyectos = await Escenario.Leer(await dev.GetAsync("/api/v1/proyectos"), HttpStatusCode.OK);
        var proyectoId = proyectos.EnumerateArray().Single(p => p.GetProperty("nombre").GetString() == DbSeeder.NombreProyecto).GetProperty("id").GetGuid();

        var sprints = await Escenario.Leer(await dev.GetAsync($"/api/v1/proyectos/{proyectoId}/sprints"), HttpStatusCode.OK);
        sprints.EnumerateArray().Select(s => s.GetProperty("estado").GetString()).Should().BeEquivalentTo(["Cerrado", "Activo", "Planificado"]);
        var activo = sprints.EnumerateArray().Single(s => s.GetProperty("estado").GetString() == "Activo").GetProperty("id").GetGuid();

        var tablero = await Escenario.Leer(await dev.GetAsync($"/api/v1/sprints/{activo}/tablero"), HttpStatusCode.OK);
        tablero.GetProperty("columnas").EnumerateArray().Select(c => c.GetProperty("historias").GetArrayLength())
            .Should().Equal(1, 1, 1, 1);

        var burndown = await Escenario.Leer(await dev.GetAsync($"/api/v1/sprints/{activo}/burndown"), HttpStatusCode.OK);
        burndown.GetProperty("puntosTotales").GetInt32().Should().Be(21);
        var hoy = burndown.GetProperty("puntos").EnumerateArray().Where(p => p.GetProperty("puntosRestantes").ValueKind != System.Text.Json.JsonValueKind.Null).Last();
        hoy.GetProperty("puntosRestantes").GetInt32().Should().Be(13, "la historia de 8 puntos ya está terminada");
    }

    [Fact]
    public async Task UsuarioDemo_PuedeEntrarConLaClaveDocumentada()
    {
        await SembrarAsync();

        var sm = await EntrarAsync(DbSeeder.EmailScrumMaster);
        var yo = await Escenario.Leer(await sm.GetAsync("/api/v1/auth/yo"), HttpStatusCode.OK);

        yo.GetProperty("email").GetString().Should().Be(DbSeeder.EmailScrumMaster);
    }
}
