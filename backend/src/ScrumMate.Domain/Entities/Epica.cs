using System.Text.RegularExpressions;
using ScrumMate.Domain.Common;

namespace ScrumMate.Domain.Entities;

/// <summary>Agrupador de historias. Tabla: epicas.</summary>
public class Epica : EntidadBase
{
    public const int TituloMaximo = 150;
    public const string ColorPorDefecto = "#4F46E5";

    private static readonly Regex ColorHex = new("^#[0-9A-Fa-f]{6}$", RegexOptions.Compiled);

    public Guid ProyectoId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    /// <summary>Color hexadecimal, por ejemplo "#7E22CE".</summary>
    public string Color { get; private set; } = ColorPorDefecto;

    private Epica() { } // EF Core

    public static Epica Crear(Guid proyectoId, string titulo, string? descripcion, string? color)
    {
        var epica = new Epica
        {
            ProyectoId = proyectoId,
            Descripcion = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim(),
            Color = NormalizarColor(color),
        };
        epica.Renombrar(titulo);
        return epica;
    }

    public void Renombrar(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new ArgumentException("El título de la épica es obligatorio.", nameof(titulo));
        }

        var limpio = titulo.Trim();
        if (limpio.Length > TituloMaximo)
        {
            throw new ArgumentException($"El título no puede superar {TituloMaximo} caracteres.", nameof(titulo));
        }

        Titulo = limpio;
    }

    private static string NormalizarColor(string? color)
    {
        if (string.IsNullOrWhiteSpace(color))
        {
            return ColorPorDefecto;
        }

        var limpio = color.Trim();
        return ColorHex.IsMatch(limpio)
            ? limpio.ToUpperInvariant()
            : throw new ArgumentException("El color debe tener el formato #RRGGBB.", nameof(color));
    }
}
