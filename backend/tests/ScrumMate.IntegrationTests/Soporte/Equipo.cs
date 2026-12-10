using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace ScrumMate.IntegrationTests.Soporte;

/// <summary>Un usuario registrado con su cliente HTTP ya autenticado.</summary>
public sealed record Usuario(Guid Id, string Email, HttpClient Http);

/// <summary>Proyecto con su equipo Scrum: Product Owner (creador), Scrum Master y Desarrollador.</summary>
public sealed record Equipo(Guid ProyectoId, Usuario Po, Usuario Sm, Usuario Dev);

/// <summary>Atajos para preparar datos a través de la API pública, como lo haría el frontend.</summary>
public static class Escenario
{
    public const string Clave = "Clave1234";

    public static async Task<Usuario> RegistrarAsync(ApiFactory factory, string nombre = "Usuario")
    {
        var http = factory.CreateClient();
        var email = $"{nombre.ToLowerInvariant()}-{Guid.NewGuid():N}@prueba.com";

        var registro = await http.PostAsJsonAsync("/api/v1/auth/registro", new { nombre, email, password = Clave });
        await Esperar(registro, HttpStatusCode.Created);

        var login = await http.PostAsJsonAsync("/api/v1/auth/login", new { email, password = Clave });
        var sesion = await Leer(login, HttpStatusCode.OK);

        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sesion.GetProperty("token").GetString());
        return new Usuario(sesion.GetProperty("usuario").GetProperty("id").GetGuid(), email, http);
    }

    public static async Task<Equipo> CrearEquipoAsync(ApiFactory factory)
    {
        var po = await RegistrarAsync(factory, "Po");
        var sm = await RegistrarAsync(factory, "Sm");
        var dev = await RegistrarAsync(factory, "Dev");

        var proyecto = await Leer(await po.Http.PostAsJsonAsync("/api/v1/proyectos",
            new { nombre = "Proyecto de prueba", descripcion = "Pruebas de integración" }), HttpStatusCode.Created);
        var id = proyecto.GetProperty("id").GetGuid();

        await Esperar(await po.Http.PostAsJsonAsync($"/api/v1/proyectos/{id}/miembros", new { email = sm.Email, rol = "ScrumMaster" }), HttpStatusCode.Created);
        await Esperar(await po.Http.PostAsJsonAsync($"/api/v1/proyectos/{id}/miembros", new { email = dev.Email, rol = "Desarrollador" }), HttpStatusCode.Created);
        return new Equipo(id, po, sm, dev);
    }

    /// <summary>Crea una historia como PO y, si se indica, la estima como Dev.</summary>
    public static async Task<Guid> CrearHistoriaAsync(Equipo equipo, string titulo, int? puntos = null)
    {
        var historia = await Leer(await equipo.Po.Http.PostAsJsonAsync($"/api/v1/proyectos/{equipo.ProyectoId}/historias",
            new { titulo, descripcion = $"Descripción de {titulo}", prioridad = "Media" }), HttpStatusCode.Created);
        var id = historia.GetProperty("id").GetGuid();

        if (puntos is { } p)
        {
            await Esperar(await equipo.Dev.Http.PatchAsJsonAsync($"/api/v1/historias/{id}/estimacion", new { puntos = p }), HttpStatusCode.OK);
        }

        return id;
    }

    /// <summary>Sprint de 14 días que empieza hoy (UTC), creado por el Scrum Master.</summary>
    public static async Task<Guid> CrearSprintAsync(Equipo equipo, string nombre = "Sprint 1", int dias = 14, int empiezaEn = 0)
    {
        var inicio = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(empiezaEn);
        var sprint = await Leer(await equipo.Sm.Http.PostAsJsonAsync($"/api/v1/proyectos/{equipo.ProyectoId}/sprints",
            new { nombre, meta = "Meta de prueba", fechaInicio = inicio, fechaFin = inicio.AddDays(dias - 1) }), HttpStatusCode.Created);
        return sprint.GetProperty("id").GetGuid();
    }

    public static Task<HttpResponseMessage> MoverAsync(Usuario usuario, Guid historiaId, string estado) =>
        usuario.Http.PatchAsJsonAsync($"/api/v1/historias/{historiaId}/estado", new { nuevoEstado = estado });

    /// <summary>Comprueba el código y devuelve el cuerpo JSON (o un JSON vacío si no hay cuerpo).</summary>
    public static async Task<JsonElement> Leer(HttpResponseMessage respuesta, HttpStatusCode esperado)
    {
        var texto = await respuesta.Content.ReadAsStringAsync();
        respuesta.StatusCode.Should().Be(esperado, "respuesta de {0} {1}: {2}",
            respuesta.RequestMessage?.Method, respuesta.RequestMessage?.RequestUri?.PathAndQuery, texto);
        return string.IsNullOrWhiteSpace(texto) ? default : JsonDocument.Parse(texto).RootElement.Clone();
    }

    public static async Task Esperar(HttpResponseMessage respuesta, HttpStatusCode esperado) => await Leer(respuesta, esperado);

    /// <summary>Comprueba un 409 de regla de negocio: el código de la regla viaja en <c>detail</c>.</summary>
    public static async Task EsperarRegla(HttpResponseMessage respuesta, string regla)
    {
        var problema = await Leer(respuesta, HttpStatusCode.Conflict);
        problema.GetProperty("detail").GetString().Should().Contain(regla);
    }
}
