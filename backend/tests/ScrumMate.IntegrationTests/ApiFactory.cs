using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;
using ScrumMate.Application.IA;
using ScrumMate.Infrastructure.Persistence;
using ScrumMate.IntegrationTests.Fakes;
using Testcontainers.PostgreSql;

namespace ScrumMate.IntegrationTests;

/// <summary>
/// Levanta la API completa en memoria contra un PostgreSQL real y la IA simulada.
/// <list type="bullet">
/// <item>Por defecto inicia un contenedor <c>postgres:16</c> con Testcontainers (CI y PC con Docker).</item>
/// <item>Si existe la variable <c>SCRUMMATE_TEST_DB</c> (cadena de conexión), usa ese servidor y crea
/// una base de datos nueva para esta ejecución, que borra al terminar.</item>
/// </list>
/// Todas las clases de prueba comparten esta instancia (colección "api"): cada prueba crea sus propios
/// usuarios y proyectos con datos únicos, así que no dependen entre sí.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string VariableBaseDatos = "SCRUMMATE_TEST_DB";

    private PostgreSqlContainer? _contenedor;
    private string _cadena = string.Empty;

    /// <summary>Modelo de IA simulado: respuestas fijas por tipo de prompt, sin Ollama.</summary>
    public FakeLlmProvider Llm { get; } = new();

    public async Task InitializeAsync()
    {
        var externa = Environment.GetEnvironmentVariable(VariableBaseDatos);
        if (!string.IsNullOrWhiteSpace(externa))
        {
            _cadena = new NpgsqlConnectionStringBuilder(externa) { Database = $"scrummate_it_{Guid.NewGuid():N}" }.ConnectionString;
        }
        else
        {
            _contenedor = new PostgreSqlBuilder()
                .WithImage("postgres:16")
                .WithDatabase("scrummate")
                .WithUsername("scrummate")
                .WithPassword("scrummate")
                .Build();
            await _contenedor.StartAsync();
            _cadena = _contenedor.GetConnectionString();
        }

        using var scope = Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Default"] = _cadena,
            ["Serilog:MinimumLevel:Default"] = "Warning",
            ["Demo:Sembrar"] = "false",
        }));
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<ILlmProvider>();
            services.AddSingleton<ILlmProvider>(Llm);
        });
    }

    public new async Task DisposeAsync()
    {
        if (_contenedor is not null)
        {
            await _contenedor.DisposeAsync();
        }
        else
        {
            using var scope = Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureDeletedAsync();
        }

        await base.DisposeAsync();
    }
}

/// <summary>Una sola API y una sola base de datos para todas las clases de prueba.</summary>
[CollectionDefinition(Nombre)]
public sealed class ColeccionApi : ICollectionFixture<ApiFactory>
{
    public const string Nombre = "api";
}
