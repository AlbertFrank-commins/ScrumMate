using System.Collections;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using ScrumMate.Application.Common.Exceptions;

namespace ScrumMate.Application.IA;

/// <summary>
/// Deserializa y valida el JSON devuelto por el modelo. Si falla, el servicio reintenta una vez
/// pidiendo al modelo que corrija el formato (commit 11).
/// </summary>
/// <remarks>
/// Tolera lo que suelen hacer los modelos pequeños: envolver el JSON en ```json ... ```,
/// escribir texto antes o después, o cambiar mayúsculas en los nombres de campo.
/// Exige que los textos obligatorios no vengan vacíos y que las listas existan.
/// </remarks>
public sealed class LlmRespuestaValidator
{
    private static readonly JsonSerializerOptions Opciones = new()
    {
        PropertyNameCaseInsensitive = true,
        AllowTrailingCommas = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly NullabilityInfoContext _nulabilidad = new();

    /// <summary>Devuelve el objeto o lanza RespuestaIaInvalidaException con el motivo.</summary>
    public T Validar<T>(string json) where T : class
    {
        if (IntentarValidar<T>(json, out var resultado, out var error))
        {
            return resultado!;
        }

        throw new RespuestaIaInvalidaException(error!);
    }

    public bool IntentarValidar<T>(string json, out T? resultado, out string? error) where T : class
    {
        resultado = null;

        var contenido = ExtraerJson(json);
        if (contenido is null)
        {
            error = "La respuesta no contiene un objeto JSON.";
            return false;
        }

        try
        {
            resultado = JsonSerializer.Deserialize<T>(contenido, Opciones);
        }
        catch (JsonException ex)
        {
            error = $"El JSON no tiene el formato esperado: {ex.Message}";
            return false;
        }

        if (resultado is null)
        {
            error = "La respuesta JSON está vacía.";
            return false;
        }

        error = BuscarFaltantes(resultado, typeof(T), ruta: string.Empty);
        if (error is not null)
        {
            resultado = null;
            return false;
        }

        return true;
    }

    /// <summary>Quita ```json ... ``` y el texto alrededor: se queda con lo que va del primer '{' al último '}'.</summary>
    private static string? ExtraerJson(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return null;
        }

        var inicio = texto.IndexOf('{');
        var fin = texto.LastIndexOf('}');
        return inicio >= 0 && fin > inicio ? texto[inicio..(fin + 1)] : null;
    }

    /// <summary>Recorre las propiedades: textos no nulos y no vacíos, listas no nulas y objetos anidados válidos.</summary>
    private string? BuscarFaltantes(object valor, Type tipo, string ruta)
    {
        foreach (var propiedad in tipo.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (propiedad.GetIndexParameters().Length > 0)
            {
                continue;
            }

            var nombre = ruta + JsonNamingPolicy.CamelCase.ConvertName(propiedad.Name);
            var contenido = propiedad.GetValue(valor);
            var admiteNulo = _nulabilidad.Create(propiedad).ReadState == NullabilityState.Nullable;

            if (contenido is null)
            {
                if (admiteNulo || propiedad.PropertyType.IsValueType)
                {
                    continue;
                }

                return $"Falta el campo \"{nombre}\".";
            }

            switch (contenido)
            {
                case string texto when !admiteNulo && string.IsNullOrWhiteSpace(texto):
                    return $"El campo \"{nombre}\" está vacío.";
                case string:
                    break;
                case IEnumerable lista:
                    var i = 0;
                    foreach (var elemento in lista)
                    {
                        if (elemento is null)
                        {
                            return $"El elemento {nombre}[{i}] está vacío.";
                        }

                        if (elemento is string s && string.IsNullOrWhiteSpace(s))
                        {
                            return $"El elemento {nombre}[{i}] está vacío.";
                        }

                        if (EsObjetoAnidado(elemento.GetType()))
                        {
                            var error = BuscarFaltantes(elemento, elemento.GetType(), $"{nombre}[{i}].");
                            if (error is not null)
                            {
                                return error;
                            }
                        }

                        i++;
                    }

                    break;
                default:
                    if (EsObjetoAnidado(contenido.GetType()))
                    {
                        var error = BuscarFaltantes(contenido, contenido.GetType(), nombre + ".");
                        if (error is not null)
                        {
                            return error;
                        }
                    }

                    break;
            }
        }

        return null;
    }

    private static bool EsObjetoAnidado(Type tipo) =>
        tipo.IsClass && tipo != typeof(string) && tipo.Namespace?.StartsWith("ScrumMate", StringComparison.Ordinal) == true;
}
