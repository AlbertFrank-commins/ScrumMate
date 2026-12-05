using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.IA;
using ScrumMate.Infrastructure.IA;

namespace ScrumMate.UnitTests.Infrastructure.Ia;

public class OllamaProviderTests
{
    /// <summary>Servidor falso: guarda la petición y devuelve la respuesta configurada.</summary>
    private sealed class ServidorFalso : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

        public ServidorFalso(Func<HttpRequestMessage, HttpResponseMessage> responder) => _responder = responder;

        public string? Ruta { get; private set; }
        public long? Longitud { get; private set; }
        public JsonElement Cuerpo { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Ruta = request.RequestUri!.AbsolutePath;
            Longitud = request.Content?.Headers.ContentLength;
            if (request.Content is not null)
            {
                Cuerpo = JsonDocument.Parse(await request.Content.ReadAsStringAsync(cancellationToken)).RootElement.Clone();
            }

            return _responder(request);
        }
    }

    private static HttpResponseMessage Json(string json, HttpStatusCode codigo = HttpStatusCode.OK) =>
        new(codigo) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private static OllamaProvider Proveedor(HttpMessageHandler servidor, string modelo = "qwen2.5:3b") =>
        new(new HttpClient(servidor) { BaseAddress = new Uri("http://ollama:11434/") },
            Options.Create(new OllamaOptions { Model = modelo }),
            NullLogger<OllamaProvider>.Instance);

    private static readonly LlmPeticion Peticion = new([LlmMensaje.Sistema("Eres útil."), LlmMensaje.Usuario("Hola")]);

    [Fact]
    public async Task GenerarAsync_EnviaElFormatoDeOllamaYDevuelveElContenido()
    {
        var servidor = new ServidorFalso(_ => Json("{\"message\":{\"role\":\"assistant\",\"content\":\"{\\\"puntos\\\":3}\"},\"done\":true}"));

        var respuesta = await Proveedor(servidor).GenerarAsync(Peticion);

        respuesta.Should().Be("{\"puntos\":3}");
        servidor.Ruta.Should().Be("/api/chat");
        servidor.Longitud.Should().BeGreaterThan(0, "el cuerpo se envía con Content-Length, no en chunked");
        servidor.Cuerpo.GetProperty("model").GetString().Should().Be("qwen2.5:3b");
        servidor.Cuerpo.GetProperty("stream").GetBoolean().Should().BeFalse();
        servidor.Cuerpo.GetProperty("format").GetString().Should().Be("json");
        servidor.Cuerpo.GetProperty("options").GetProperty("temperature").GetDouble().Should().Be(0.3);
        var mensajes = servidor.Cuerpo.GetProperty("messages");
        mensajes.GetArrayLength().Should().Be(2);
        mensajes[0].GetProperty("role").GetString().Should().Be("system");
        mensajes[1].GetProperty("content").GetString().Should().Be("Hola");
    }

    [Fact]
    public async Task GenerarAsync_SinFormatoJson_NoEnviaFormat()
    {
        var servidor = new ServidorFalso(_ => Json("{\"message\":{\"role\":\"assistant\",\"content\":\"hola\"},\"done\":true}"));

        await Proveedor(servidor).GenerarAsync(Peticion with { FormatoJson = false });

        servidor.Cuerpo.TryGetProperty("format", out _).Should().BeFalse();
    }

    [Fact]
    public async Task GenerarStreamAsync_LeeNdjsonHastaDone()
    {
        const string ndjson =
            "{\"message\":{\"role\":\"assistant\",\"content\":\"El sprint \"},\"done\":false}\n" +
            "{\"message\":{\"role\":\"assistant\",\"content\":\"va bien.\"},\"done\":false}\n" +
            "{\"message\":{\"role\":\"assistant\",\"content\":\"\"},\"done\":true}\n";
        var servidor = new ServidorFalso(_ => Json(ndjson));

        var partes = new List<string>();
        await foreach (var parte in Proveedor(servidor).GenerarStreamAsync(Peticion with { FormatoJson = false }))
        {
            partes.Add(parte);
        }

        partes.Should().Equal("El sprint ", "va bien.");
        servidor.Cuerpo.GetProperty("stream").GetBoolean().Should().BeTrue();
    }

    [Fact]
    public async Task GenerarAsync_ModeloNoDescargado_LanzaIaNoDisponible()
    {
        var servidor = new ServidorFalso(_ => Json("{\"error\":\"model 'qwen2.5:3b' not found\"}", HttpStatusCode.NotFound));

        var accion = () => Proveedor(servidor).GenerarAsync(Peticion);

        (await accion.Should().ThrowAsync<IaNoDisponibleException>()).WithMessage("*no está descargado*");
    }

    [Fact]
    public async Task GenerarAsync_OllamaApagado_LanzaIaNoDisponible()
    {
        var servidor = new ServidorFalso(_ => throw new HttpRequestException("Connection refused"));

        var accion = () => Proveedor(servidor).GenerarAsync(Peticion);

        (await accion.Should().ThrowAsync<IaNoDisponibleException>()).WithMessage("*No se pudo conectar*");
    }

    [Fact]
    public async Task GenerarAsync_TiempoAgotado_LanzaIaNoDisponible()
    {
        var servidor = new ServidorFalso(_ => throw new TaskCanceledException("timeout"));

        var accion = () => Proveedor(servidor).GenerarAsync(Peticion);

        (await accion.Should().ThrowAsync<IaNoDisponibleException>()).WithMessage("*tardó más de*");
    }

    [Theory]
    [InlineData("qwen2.5:3b", "qwen2.5:3b", true)]
    [InlineData("llama3", "llama3:latest", true)]
    [InlineData("qwen2.5:3b", "llama3:latest", false)]
    public async Task ComprobarAsync_DiceSiElModeloEstaDescargado(string configurado, string descargado, bool disponible)
    {
        var servidor = new ServidorFalso(_ => Json($"{{\"models\":[{{\"name\":\"{descargado}\"}}]}}"));

        var estado = await Proveedor(servidor, configurado).ComprobarAsync();

        estado.Disponible.Should().Be(disponible);
        servidor.Ruta.Should().Be("/api/tags");
    }

    [Fact]
    public async Task ComprobarAsync_OllamaApagado_NoLanza()
    {
        var servidor = new ServidorFalso(_ => throw new HttpRequestException("Connection refused"));

        var estado = await Proveedor(servidor).ComprobarAsync();

        estado.Disponible.Should().BeFalse();
        estado.Mensaje.Should().Contain("No se pudo conectar");
    }
}
