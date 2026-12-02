using ScrumMate.Domain.Common;

namespace ScrumMate.Domain.Entities;

/// <summary>Criterio en formato Dado / Cuando / Entonces. Tabla: criterios_aceptacion.</summary>
public class CriterioAceptacion : EntidadBase
{
    public Guid HistoriaId { get; private set; }
    public string Dado { get; private set; } = string.Empty;
    public string Cuando { get; private set; } = string.Empty;
    public string Entonces { get; private set; } = string.Empty;
    public bool Cumplido { get; private set; }

    public const int TextoMaximo = 500;

    private CriterioAceptacion() { } // EF Core

    public static CriterioAceptacion Crear(Guid historiaId, string dado, string cuando, string entonces) => new()
    {
        HistoriaId = historiaId,
        Dado = Validar(dado, nameof(dado), "Dado"),
        Cuando = Validar(cuando, nameof(cuando), "Cuando"),
        Entonces = Validar(entonces, nameof(entonces), "Entonces"),
    };

    private static string Validar(string texto, string parametro, string etiqueta)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            throw new ArgumentException($"El campo \"{etiqueta}\" es obligatorio.", parametro);
        }

        var limpio = texto.Trim();
        return limpio.Length <= TextoMaximo
            ? limpio
            : throw new ArgumentException($"El campo \"{etiqueta}\" no puede superar {TextoMaximo} caracteres.", parametro);
    }

    /// <summary>Usar Historia.MarcarCriterio, que comprueba que la historia no esté terminada.</summary>
    public void MarcarCumplido(bool cumplido)
    {
        Cumplido = cumplido;
    }
}
