using System.Runtime.CompilerServices;
using ScrumMate.Application.IA;

namespace ScrumMate.UnitTests.Application.Ia;

/// <summary>Modelo falso que devuelve, en orden, las respuestas que se le dan y guarda las peticiones recibidas.</summary>
internal sealed class LlmGuionado : ILlmProvider
{
    private readonly Queue<string> _respuestas;

    public LlmGuionado(params string[] respuestas) => _respuestas = new Queue<string>(respuestas);

    public List<LlmPeticion> Peticiones { get; } = [];

    public string Modelo => "modelo-prueba";

    public Task<string> GenerarAsync(LlmPeticion peticion, CancellationToken ct = default)
    {
        Peticiones.Add(peticion);
        return Task.FromResult(_respuestas.Dequeue());
    }

    public async IAsyncEnumerable<string> GenerarStreamAsync(LlmPeticion peticion, [EnumeratorCancellation] CancellationToken ct = default)
    {
        Peticiones.Add(peticion);
        foreach (var parte in _respuestas.Dequeue().Split('|'))
        {
            await Task.Yield();
            yield return parte;
        }
    }

    public Task<EstadoLlm> ComprobarAsync(CancellationToken ct = default) =>
        Task.FromResult(new EstadoLlm(true, Modelo, "listo"));
}
