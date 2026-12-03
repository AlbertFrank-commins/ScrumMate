using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using ScrumMate.Application.IA;

namespace ScrumMate.Infrastructure.IA;

/// <summary>
/// Lee /prompts/&lt;nombre&gt;.md, quita la cabecera de metadatos (entre líneas ---) y guarda el texto en memoria.
/// En Docker la carpeta se copia a /app/prompts.
/// </summary>
public sealed partial class FilePromptRepository : IPromptRepository
{
    private readonly ConcurrentDictionary<string, string> _cache = new();
    private readonly Lazy<string> _carpeta;

    public FilePromptRepository(IOptions<OllamaOptions> options)
    {
        var ruta = options.Value.RutaPrompts;
        _carpeta = new Lazy<string>(() => ResolverCarpeta(ruta));
    }

    /// <param name="nombre">Nombre con versión, por ejemplo "generar-historias.v1".</param>
    public string ObtenerPlantilla(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre) || !NombreValido().IsMatch(nombre))
        {
            throw new ArgumentException($"El nombre de plantilla \"{nombre}\" no es válido. Formato: nombre.v1", nameof(nombre));
        }

        return _cache.GetOrAdd(nombre, Cargar);
    }

    public string Renderizar(string nombre, IReadOnlyDictionary<string, string> variables)
    {
        var texto = Variable().Replace(ObtenerPlantilla(nombre), coincidencia =>
        {
            var clave = coincidencia.Groups[1].Value;
            return variables.TryGetValue(clave, out var valor)
                ? valor
                : throw new InvalidOperationException($"La plantilla \"{nombre}\" necesita la variable \"{clave}\".");
        });

        return texto;
    }

    private string Cargar(string nombre)
    {
        var archivo = Path.Combine(_carpeta.Value, nombre + ".md");
        if (!File.Exists(archivo))
        {
            throw new FileNotFoundException($"No existe la plantilla de prompt \"{nombre}\" en {_carpeta.Value}.", archivo);
        }

        return QuitarCabecera(File.ReadAllText(archivo)).Trim();
    }

    /// <summary>La cabecera va entre una primera línea "---" y la siguiente "---".</summary>
    internal static string QuitarCabecera(string contenido)
    {
        var texto = contenido.Replace("\r\n", "\n");
        if (!texto.StartsWith("---\n", StringComparison.Ordinal))
        {
            return texto;
        }

        var cierre = texto.IndexOf("\n---", 4, StringComparison.Ordinal);
        if (cierre < 0)
        {
            return texto;
        }

        var finLinea = texto.IndexOf('\n', cierre + 4);
        return finLinea < 0 ? string.Empty : texto[(finLinea + 1)..];
    }

    private static string ResolverCarpeta(string ruta)
    {
        if (Path.IsPathRooted(ruta))
        {
            return ruta;
        }

        foreach (var inicio in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            var directa = Path.GetFullPath(Path.Combine(inicio, ruta));
            if (Directory.Exists(directa))
            {
                return directa;
            }

            // Busca hacia arriba una carpeta con el mismo nombre (por ejemplo, "prompts" en la raíz del repo).
            for (var dir = new DirectoryInfo(inicio); dir is not null; dir = dir.Parent)
            {
                var candidata = Path.Combine(dir.FullName, Path.GetFileName(ruta.TrimEnd('/', '\\')));
                if (Directory.Exists(candidata))
                {
                    return candidata;
                }
            }
        }

        return Path.GetFullPath(ruta);
    }

    [GeneratedRegex(@"^[a-z0-9]+(-[a-z0-9]+)*\.v[0-9]+$")]
    private static partial Regex NombreValido();

    [GeneratedRegex(@"\{\{\s*([A-Za-z0-9_]+)\s*\}\}")]
    private static partial Regex Variable();
}
