namespace ScrumMate.Application.IA;

/// <summary>
/// Único contrato para hablar con un modelo de lenguaje.
/// Producción: OllamaProvider (Infrastructure). Pruebas: FakeLlmProvider.
/// Si el modelo no responde, las implementaciones lanzan IaNoDisponibleException.
/// </summary>
public interface ILlmProvider
{
    /// <summary>Nombre del modelo en uso, por ejemplo "qwen2.5:3b".</summary>
    string Modelo { get; }

    Task<string> GenerarAsync(LlmPeticion peticion, CancellationToken ct = default);

    IAsyncEnumerable<string> GenerarStreamAsync(LlmPeticion peticion, CancellationToken ct = default);

    /// <summary>Comprueba si el servidor responde y si el modelo está descargado. No lanza excepciones.</summary>
    Task<EstadoLlm> ComprobarAsync(CancellationToken ct = default);
}

public sealed record LlmMensaje(string Rol, string Contenido)
{
    public static LlmMensaje Sistema(string contenido) => new("system", contenido);

    public static LlmMensaje Usuario(string contenido) => new("user", contenido);

    public static LlmMensaje Asistente(string contenido) => new("assistant", contenido);
}

/// <param name="Mensajes">Conversación: "system", "user", "assistant".</param>
/// <param name="FormatoJson">Si es true se pide al modelo responder en JSON.</param>
public sealed record LlmPeticion(IReadOnlyList<LlmMensaje> Mensajes, bool FormatoJson = true, double Temperatura = 0.3);

/// <param name="Disponible">El servidor responde y el modelo está descargado.</param>
/// <param name="Mensaje">Explicación para mostrar al usuario.</param>
public sealed record EstadoLlm(bool Disponible, string Modelo, string Mensaje);
