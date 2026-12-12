using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using ScrumMate.Infrastructure.IA;

namespace ScrumMate.UnitTests.Infrastructure.Ia;

public sealed class FilePromptRepositoryTests : IDisposable
{
    private readonly string _carpeta = Path.Combine(Path.GetTempPath(), "prompts-" + Guid.NewGuid().ToString("N"));

    public FilePromptRepositoryTests()
    {
        Directory.CreateDirectory(_carpeta);
        File.WriteAllText(Path.Combine(_carpeta, "saludo.v1.md"),
            "---\r\nversion: 1\r\nvariables: [nombre, proyecto]\r\n---\r\n\r\nHola {{nombre}}, bienvenido a {{ proyecto }}.\r\n");
    }

    public void Dispose() => Directory.Delete(_carpeta, recursive: true);

    private static FilePromptRepository Repositorio(string ruta) =>
        new(Options.Create(new OllamaOptions { RutaPrompts = ruta }));

    [Fact]
    public void ObtenerPlantilla_QuitaLaCabecera()
    {
        Repositorio(_carpeta).ObtenerPlantilla("saludo.v1").Should().Be("Hola {{nombre}}, bienvenido a {{ proyecto }}.");
    }

    [Fact]
    public void Renderizar_ReemplazaLasVariables()
    {
        var texto = Repositorio(_carpeta).Renderizar("saludo.v1",
            new Dictionary<string, string> { ["nombre"] = "Albert", ["proyecto"] = "ScrumMate" });

        texto.Should().Be("Hola Albert, bienvenido a ScrumMate.");
    }

    [Fact]
    public void Renderizar_FaltaUnaVariable_Lanza()
    {
        var accion = () => Repositorio(_carpeta).Renderizar("saludo.v1", new Dictionary<string, string> { ["nombre"] = "Albert" });

        accion.Should().Throw<InvalidOperationException>().WithMessage("*\"proyecto\"*");
    }

    [Fact]
    public void ObtenerPlantilla_NoExiste_Lanza()
    {
        var accion = () => Repositorio(_carpeta).ObtenerPlantilla("no-existe.v1");

        accion.Should().Throw<FileNotFoundException>();
    }

    [Theory]
    [InlineData("../secretos.v1")]
    [InlineData("saludo")]
    [InlineData("Saludo.V1")]
    public void ObtenerPlantilla_NombreInvalido_Lanza(string nombre)
    {
        var accion = () => Repositorio(_carpeta).ObtenerPlantilla(nombre);

        accion.Should().Throw<ArgumentException>();
    }

    /// <summary>Las plantillas reales de /prompts cargan y usan exactamente las variables que declaran.</summary>
    [Theory]
    [InlineData("generar-historias.v1")]
    [InlineData("generar-criterios.v1")]
    [InlineData("estimar.v1")]
    [InlineData("estimar.v2")]
    [InlineData("resumir-sprint.v1")]
    [InlineData("chat-proyecto.v1")]
    public void PlantillasDelRepositorio_SeRenderizanConSusVariables(string nombre)
    {
        var repositorio = Repositorio("prompts");
        var carpeta = BuscarCarpetaPrompts();
        var declaradas = Regex.Match(File.ReadAllText(Path.Combine(carpeta, nombre + ".md")), @"variables:\s*\[(.*?)\]")
            .Groups[1].Value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        var texto = repositorio.Renderizar(nombre, declaradas.ToDictionary(v => v, v => $"<{v}>"));

        declaradas.Should().NotBeEmpty();
        texto.Should().NotContain("{{").And.NotStartWith("---");
        foreach (var variable in declaradas)
        {
            texto.Should().Contain($"<{variable}>");
        }
    }

    private static string BuscarCarpetaPrompts()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidata = Path.Combine(dir.FullName, "prompts");
            if (File.Exists(Path.Combine(candidata, "estimar.v1.md")))
            {
                return candidata;
            }
        }

        throw new DirectoryNotFoundException("No se encontró la carpeta prompts del repositorio.");
    }
}
