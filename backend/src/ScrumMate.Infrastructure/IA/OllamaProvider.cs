using System.Net;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.IA;

namespace ScrumMate.Infrastructure.IA;

/// <summary>Cliente HTTP de Ollama: POST {BaseUrl}/api/chat y GET {BaseUrl}/api/tags.</summary>
public sealed class OllamaProvider : ILlmProvider
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly HttpClient _http;
    private readonly OllamaOptions _options;
    private readonly ILogger<OllamaProvider> _logger;

    public OllamaProvider(HttpClient http, IOptions<OllamaOptions> options, ILogger<OllamaProvider> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    public string Modelo => _options.Model;

    public async Task<string> GenerarAsync(LlmPeticion peticion, CancellationToken ct = default)
    {
        using var respuesta = await EnviarAsync(peticion, stream: false, HttpCompletionOption.ResponseContentRead, ct);

        RespuestaChat? cuerpo;
        try
        {
            cuerpo = await respuesta.Content.ReadFromJsonAsync<RespuestaChat>(Json, ct);
        }
        catch (JsonException ex)
        {
            throw new RespuestaIaInvalidaException($"Ollama devolvió una respuesta que no se pudo leer: {ex.Message}");
        }

        return cuerpo?.Message?.Content
            ?? throw new RespuestaIaInvalidaException("Ollama devolvió una respuesta sin contenido.");
    }

    public async IAsyncEnumerable<string> GenerarStreamAsync(LlmPeticion peticion, [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var respuesta = await EnviarAsync(peticion, stream: true, HttpCompletionOption.ResponseHeadersRead, ct);
        await using var flujo = await respuesta.Content.ReadAsStreamAsync(ct);
        using var lector = new StreamReader(flujo);

        // Ollama envía NDJSON: un objeto JSON por línea hasta "done": true.
        while (await lector.ReadLineAsync(ct) is { } linea)
        {
            if (string.IsNullOrWhiteSpace(linea))
            {
                continue;
            }

            var fragmento = JsonSerializer.Deserialize<RespuestaChat>(linea, Json);
            if (!string.IsNullOrEmpty(fragmento?.Error))
            {
                throw new IaNoDisponibleException($"El modelo de IA falló: {fragmento.Error}");
            }

            if (!string.IsNullOrEmpty(fragmento?.Message?.Content))
            {
                yield return fragmento.Message.Content;
            }

            if (fragmento?.Done == true)
            {
                yield break;
            }
        }
    }

    public async Task<EstadoLlm> ComprobarAsync(CancellationToken ct = default)
    {
        try
        {
            using var tiempo = CancellationTokenSource.CreateLinkedTokenSource(ct);
            tiempo.CancelAfter(TimeSpan.FromSeconds(5));

            var etiquetas = await _http.GetFromJsonAsync<RespuestaTags>("api/tags", Json, tiempo.Token);
            var descargado = etiquetas?.Models?.Any(m => MismoModelo(m.Name, _options.Model)) == true;

            return descargado
                ? new EstadoLlm(true, _options.Model, "El asistente de IA está listo.")
                : new EstadoLlm(false, _options.Model,
                    $"Ollama responde, pero el modelo {_options.Model} no está descargado. Ejecuta: docker compose up -d ollama-init");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning("Ollama no responde en {Url}: {Motivo}", _options.BaseUrl, ex.Message);
            return new EstadoLlm(false, _options.Model,
                $"No se pudo conectar con Ollama en {_options.BaseUrl}. Comprueba que el contenedor esté encendido.");
        }
    }

    private async Task<HttpResponseMessage> EnviarAsync(LlmPeticion peticion, bool stream, HttpCompletionOption completado, CancellationToken ct)
    {
        var cuerpo = new PeticionChat(
            _options.Model,
            peticion.Mensajes.Select(m => new MensajeChat(m.Rol, m.Contenido)).ToList(),
            stream,
            peticion.FormatoJson ? "json" : null,
            new OpcionesChat(peticion.Temperatura));

        HttpResponseMessage respuesta;
        try
        {
            // Cuerpo completo con Content-Length (no "chunked"): lo aceptan Ollama y cualquier proxy delante de él.
            var json = JsonSerializer.Serialize(cuerpo, Json);
            using var mensaje = new HttpRequestMessage(HttpMethod.Post, "api/chat")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
            respuesta = await _http.SendAsync(mensaje, completado, ct);
        }
        catch (HttpRequestException ex)
        {
            throw new IaNoDisponibleException(
                $"No se pudo conectar con el asistente de IA ({_options.BaseUrl}). Comprueba que Ollama esté encendido.", ex);
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new IaNoDisponibleException(
                $"El asistente de IA tardó más de {_options.TimeoutSegundos} segundos en responder. Inténtalo de nuevo.", ex);
        }

        if (respuesta.IsSuccessStatusCode)
        {
            return respuesta;
        }

        var detalle = await LeerErrorAsync(respuesta, ct);
        respuesta.Dispose();

        throw respuesta.StatusCode == HttpStatusCode.NotFound
            ? new IaNoDisponibleException(
                $"El modelo {_options.Model} no está descargado en Ollama. Ejecuta: docker compose up -d ollama-init")
            : new IaNoDisponibleException($"Ollama respondió {(int)respuesta.StatusCode}: {detalle}");
    }

    private static async Task<string> LeerErrorAsync(HttpResponseMessage respuesta, CancellationToken ct)
    {
        var texto = await respuesta.Content.ReadAsStringAsync(ct);
        try
        {
            return JsonSerializer.Deserialize<RespuestaChat>(texto, Json)?.Error ?? texto;
        }
        catch (JsonException)
        {
            return texto;
        }
    }

    /// <summary>"qwen2.5:3b" coincide con "qwen2.5:3b"; "llama3" coincide con "llama3:latest".</summary>
    private static bool MismoModelo(string? descargado, string configurado) =>
        string.Equals(descargado, configurado, StringComparison.OrdinalIgnoreCase)
        || (!configurado.Contains(':') && string.Equals(descargado, configurado + ":latest", StringComparison.OrdinalIgnoreCase));

    private sealed record PeticionChat(string Model, IReadOnlyList<MensajeChat> Messages, bool Stream, string? Format, OpcionesChat Options);

    private sealed record MensajeChat(string Role, string Content);

    private sealed record OpcionesChat(double Temperature);

    private sealed record RespuestaChat(MensajeChat? Message, bool Done, string? Error);

    private sealed record RespuestaTags(IReadOnlyList<ModeloTag>? Models);

    private sealed record ModeloTag(string? Name);
}
