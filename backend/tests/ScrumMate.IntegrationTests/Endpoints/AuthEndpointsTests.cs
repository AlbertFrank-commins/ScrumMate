using System.Net;
using System.Net.Http.Json;
using ScrumMate.IntegrationTests.Soporte;

namespace ScrumMate.IntegrationTests.Endpoints;

[Collection(ColeccionApi.Nombre)]
public class AuthEndpointsTests
{
    private readonly ApiFactory _factory;

    public AuthEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Registro_Y_Login_DevuelveToken()
    {
        var usuario = await Escenario.RegistrarAsync(_factory, "Albert");

        var yo = await Escenario.Leer(await usuario.Http.GetAsync("/api/v1/auth/yo"), HttpStatusCode.OK);

        yo.GetProperty("id").GetGuid().Should().Be(usuario.Id);
        yo.GetProperty("email").GetString().Should().Be(usuario.Email);
    }

    [Fact]
    public async Task Registro_CorreoRepetido_Devuelve409()
    {
        var usuario = await Escenario.RegistrarAsync(_factory);

        var repetido = await _factory.CreateClient().PostAsJsonAsync("/api/v1/auth/registro",
            new { nombre = "Otro", email = usuario.Email.ToUpperInvariant(), password = Escenario.Clave });

        await Escenario.Esperar(repetido, HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Login_ClaveIncorrecta_Devuelve401()
    {
        var usuario = await Escenario.RegistrarAsync(_factory);

        var login = await _factory.CreateClient().PostAsJsonAsync("/api/v1/auth/login", new { email = usuario.Email, password = "Otra1234" });

        await Escenario.Esperar(login, HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Registro_DatosInvalidos_Devuelve400ConElCampo()
    {
        var respuesta = await _factory.CreateClient().PostAsJsonAsync("/api/v1/auth/registro",
            new { nombre = "", email = "no-es-correo", password = "corta" });

        var problema = await Escenario.Leer(respuesta, HttpStatusCode.BadRequest);
        problema.GetProperty("errors").EnumerateObject().Select(e => e.Name)
            .Should().Contain(n => n.Equals("email", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task SinToken_Devuelve401()
    {
        var respuesta = await _factory.CreateClient().GetAsync("/api/v1/proyectos");

        respuesta.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
