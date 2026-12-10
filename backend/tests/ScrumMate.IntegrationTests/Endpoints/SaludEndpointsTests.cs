using System.Net;
using ScrumMate.IntegrationTests.Soporte;

namespace ScrumMate.IntegrationTests.Endpoints;

[Collection(ColeccionApi.Nombre)]
public class SaludEndpointsTests
{
    private readonly ApiFactory _factory;

    public SaludEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Health_LaApiEstaViva()
    {
        var respuesta = await _factory.CreateClient().GetAsync("/health");

        respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task HealthReady_RevisaPostgresYOllama()
    {
        var salud = await Escenario.Leer(await _factory.CreateClient().GetAsync("/health/ready"), HttpStatusCode.OK);

        salud.GetProperty("estado").GetString().Should().Be("Healthy");
        var dependencias = salud.GetProperty("dependencias");
        dependencias.GetProperty("postgres").GetProperty("estado").GetString().Should().Be("Healthy");
        dependencias.GetProperty("ollama").GetProperty("estado").GetString().Should().Be("Healthy");
    }
}
