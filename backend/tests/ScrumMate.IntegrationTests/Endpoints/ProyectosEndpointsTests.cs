using System.Net;
using System.Net.Http.Json;
using ScrumMate.IntegrationTests.Soporte;

namespace ScrumMate.IntegrationTests.Endpoints;

[Collection(ColeccionApi.Nombre)]
public class ProyectosEndpointsTests
{
    private readonly ApiFactory _factory;

    public ProyectosEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Crear_ElCreadorQuedaComoProductOwner()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);

        var proyecto = await Escenario.Leer(await equipo.Po.Http.GetAsync($"/api/v1/proyectos/{equipo.ProyectoId}"), HttpStatusCode.OK);

        var miembros = proyecto.GetProperty("miembros").EnumerateArray().ToList();
        miembros.Should().HaveCount(3);
        miembros.Single(m => m.GetProperty("usuarioId").GetGuid() == equipo.Po.Id)
            .GetProperty("rol").GetString().Should().Be("ProductOwner");
    }

    [Fact]
    public async Task RN09_QuitarAlUnicoProductOwner_Devuelve409()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);

        var respuesta = await equipo.Po.Http.DeleteAsync($"/api/v1/proyectos/{equipo.ProyectoId}/miembros/{equipo.Po.Id}");

        await Escenario.EsperarRegla(respuesta, "RN-09");
    }

    [Fact]
    public async Task UsuarioAjeno_NoVeElProyecto_Devuelve403()
    {
        var equipo = await Escenario.CrearEquipoAsync(_factory);
        var ajeno = await Escenario.RegistrarAsync(_factory, "Ajeno");

        var respuesta = await ajeno.Http.GetAsync($"/api/v1/proyectos/{equipo.ProyectoId}");

        respuesta.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task ProyectoInexistente_Devuelve404()
    {
        var usuario = await Escenario.RegistrarAsync(_factory);

        var respuesta = await usuario.Http.PutAsJsonAsync($"/api/v1/proyectos/{Guid.NewGuid()}", new { nombre = "X", descripcion = (string?)null });

        respuesta.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
