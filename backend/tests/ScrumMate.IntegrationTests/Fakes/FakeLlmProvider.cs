using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using ScrumMate.Application.IA;

namespace ScrumMate.IntegrationTests.Fakes;

/// <summary>
/// Modelo falso para CI: elige la respuesta de Fakes/Respuestas/*.json según el prompt recibido.
/// Una prueba puede forzar respuestas concretas con <see cref="Encolar"/> (por ejemplo, JSON inválido).
/// </summary>
public sealed class FakeLlmProvider : ILlmProvider
{
    /// <summary>Texto del chat, partido en fragmentos como los envía Ollama.</summary>
    public static readonly string[] FragmentosChat = ["El sprint ", "va según lo previsto."];

    private static readonly (string Pista, string Archivo)[] Respuestas =
    [
        ("historias de usuario", "generar-historias.json"),
        ("criterios de aceptación", "generar-criterios.json"),
        ("Estima el esfuerzo", "estimar.json"),
        ("Resume el estado del sprint", "resumir-sprint.json"),
    ];

    private readonly ConcurrentQueue<string> _forzadas = new();

    public string Modelo => "fake";

    /// <summary>Las próximas llamadas a GenerarAsync devuelven estos textos, en orden.</summary>
    public void Encolar(params string[] respuestas)
    {
        foreach (var respuesta in respuestas)
        {
            _forzadas.Enqueue(respuesta);
        }
    }

    public Task<string> GenerarAsync(LlmPeticion peticion, CancellationToken ct = default)
    {
        if (_forzadas.TryDequeue(out var forzada))
        {
            return Task.FromResult(forzada);
        }

        var prompt = peticion.Mensajes[0].Contenido;
        var archivo = Respuestas.FirstOrDefault(r => prompt.Contains(r.Pista, StringComparison.Ordinal)).Archivo
            ?? throw new InvalidOperationException("FakeLlmProvider no tiene respuesta para este prompt.");

        return File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Fakes", "Respuestas", archivo), ct);
    }

    public Task<EstadoLlm> ComprobarAsync(CancellationToken ct = default) =>
        Task.FromResult(new EstadoLlm(true, Modelo, "Modelo falso para pruebas."));

    public async IAsyncEnumerable<string> GenerarStreamAsync(LlmPeticion peticion, [EnumeratorCancellation] CancellationToken ct = default)
    {
        foreach (var fragmento in FragmentosChat)
        {
            await Task.Yield();
            yield return fragmento;
        }
    }
}
