using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ScrumMate.Api.Middleware;
using ScrumMate.Api.Services;
using ScrumMate.Application;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Infrastructure;
using ScrumMate.Infrastructure.Auth;
using ScrumMate.Infrastructure.IA;
using ScrumMate.Infrastructure.Persistence;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, config) => config
    .ReadFrom.Configuration(context.Configuration)
    .WriteTo.Console());

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioActual, UsuarioActual>();

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = RespuestaModeloInvalido.Crear)
    // Los enums viajan como texto ("ProductOwner", "EnRevision"), igual que en frontend/src/api/tipos.ts.
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "ScrumMate API", Version = "v1" });

    // Botón "Authorize" en Swagger: pegar solo el token, sin la palabra Bearer.
    var esquema = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
    };
    options.AddSecurityDefinition("Bearer", esquema);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { [esquema] = Array.Empty<string>() });

    var xml = Path.Combine(AppContext.BaseDirectory, $"{typeof(Program).Assembly.GetName().Name}.xml");
    if (File.Exists(xml))
    {
        options.IncludeXmlComments(xml);
    }
});

var jwt = builder.Configuration.GetSection(JwtOptions.Seccion).Get<JwtOptions>() ?? new JwtOptions();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false; // conserva "sub", "email" y "name" tal como vienen en el token
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = "name",
        };
    });
builder.Services.AddAuthorization();

// /health: la API está viva (sin dependencias).
// /health/ready: PostgreSQL (Unhealthy → 503 si no responde) y Ollama (Degraded → 200 si no responde).
builder.Services.AddHealthChecks()
    .AddCheck<PostgresHealthCheck>("postgres", tags: ["ready"])
    .AddCheck<OllamaHealthCheck>("ollama", tags: ["ready"]);

builder.Services.AddCors(options => options.AddPolicy("web", policy => policy
    .WithOrigins(builder.Configuration["Cors:Origen"] ?? "http://localhost:5173")
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

// El log de peticiones va primero para registrar el código final (400, 401, 409...) que deja el middleware de errores.
app.UseSerilogRequestLogging(opciones => opciones.GetLevel = (contexto, _, ex) =>
    ex is not null || (contexto.Response.StatusCode >= 500 && contexto.Response.StatusCode is not (502 or 503))
        ? LogEventLevel.Error
        : contexto.Response.StatusCode is 502 or 503 ? LogEventLevel.Warning : LogEventLevel.Information);
app.UseMiddleware<ManejoErroresMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("web");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = chequeo => chequeo.Tags.Contains("ready"),
    ResponseWriter = RespuestaSalud.EscribirAsync,
});

if (app.Environment.IsDevelopment())
{
    // En desarrollo se aplican las migraciones pendientes al arrancar.
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        await db.Database.MigrateAsync();

        // Datos de demostración (Demo:Sembrar). Solo la primera vez: si ya existen, no hace nada.
        if (app.Configuration.GetValue<bool>(DbSeeder.SeccionConfiguracion))
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DbSeeder>();
            if (await seeder.SembrarAsync())
            {
                app.Logger.LogInformation("Datos de demostración creados. Entra con {Email} / {Password}.",
                    DbSeeder.EmailProductOwner, DbSeeder.PasswordDemo);
            }
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "No se pudieron aplicar las migraciones o los datos demo. ¿Está corriendo PostgreSQL? (docker compose up -d db)");
    }
}

app.Run();

/// <summary>Necesario para WebApplicationFactory en las pruebas de integración.</summary>
public partial class Program { }
