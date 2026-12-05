namespace ScrumMate.Infrastructure.IA;

/// <summary>Sección "Ollama" (variables Ollama__BaseUrl, Ollama__Model, Ollama__TimeoutSegundos, Ollama__RutaPrompts).</summary>
public sealed class OllamaOptions
{
    public const string Seccion = "Ollama";

    public string BaseUrl { get; set; } = "http://localhost:11434";
    public string Model { get; set; } = "qwen2.5:3b";

    /// <summary>Tiempo máximo de una respuesta completa. Un modelo de 3B en CPU puede tardar 20-40 s.</summary>
    public int TimeoutSegundos { get; set; } = 120;

    /// <summary>Carpeta de plantillas. Si es relativa, se busca desde la carpeta actual y sus carpetas padre.</summary>
    public string RutaPrompts { get; set; } = "prompts";
}
