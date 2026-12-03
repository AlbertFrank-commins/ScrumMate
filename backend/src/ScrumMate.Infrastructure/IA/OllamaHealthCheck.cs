using Microsoft.Extensions.Diagnostics.HealthChecks;
using ScrumMate.Application.IA;

namespace ScrumMate.Infrastructure.IA;

/// <summary>
/// Chequeo de /health/ready. Si Ollama no está, responde Degraded (HTTP 200): la app sigue
/// sirviendo todo lo demás y Kubernetes no la saca de servicio por culpa de la IA.
/// </summary>
public sealed class OllamaHealthCheck : IHealthCheck
{
    private readonly ILlmProvider _llm;

    public OllamaHealthCheck(ILlmProvider llm)
    {
        _llm = llm;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var estado = await _llm.ComprobarAsync(cancellationToken);
        return estado.Disponible
            ? HealthCheckResult.Healthy(estado.Mensaje)
            : HealthCheckResult.Degraded(estado.Mensaje);
    }
}
