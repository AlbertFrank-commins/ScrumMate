using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ScrumMate.Infrastructure.Persistence;

/// <summary>
/// Chequeo de /health/ready. Sin base de datos la API no puede atender: responde Unhealthy (HTTP 503)
/// para que Kubernetes no le envíe tráfico hasta que PostgreSQL vuelva.
/// </summary>
public sealed class PostgresHealthCheck : IHealthCheck
{
    private readonly AppDbContext _db;

    public PostgresHealthCheck(AppDbContext db)
    {
        _db = db;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _db.Database.CanConnectAsync(cancellationToken)
                ? HealthCheckResult.Healthy("PostgreSQL responde.")
                : HealthCheckResult.Unhealthy("No se pudo conectar con PostgreSQL.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("No se pudo conectar con PostgreSQL.", ex);
        }
    }
}
