using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ScrumMate.Infrastructure.Persistence;

/// <summary>
/// Convierte columnas, claves, índices y relaciones a snake_case (PasswordHash → password_hash).
/// Los nombres de tabla se definen a mano en cada configuración.
/// </summary>
internal static class SnakeCaseExtensions
{
    public static void UsarSnakeCase(this ModelBuilder modelBuilder)
    {
        foreach (var entidad in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var propiedad in entidad.GetProperties())
            {
                propiedad.SetColumnName(ASnakeCase(propiedad.Name));
            }

            foreach (var clave in entidad.GetKeys())
            {
                clave.SetName(ASnakeCase(clave.GetName() ?? string.Empty));
            }

            foreach (var foranea in entidad.GetForeignKeys())
            {
                foranea.SetConstraintName(ASnakeCase(foranea.GetConstraintName() ?? string.Empty));
            }

            foreach (var indice in entidad.GetIndexes())
            {
                indice.SetDatabaseName(ASnakeCase(indice.GetDatabaseName() ?? string.Empty));
            }
        }
    }

    public static string ASnakeCase(string nombre)
    {
        if (string.IsNullOrEmpty(nombre))
        {
            return nombre;
        }

        var sb = new StringBuilder(nombre.Length + 8);
        for (var i = 0; i < nombre.Length; i++)
        {
            var c = nombre[i];
            if (char.IsUpper(c))
            {
                var anteriorEsMinuscula = i > 0 && char.IsLower(nombre[i - 1]);
                var siguienteEsMinuscula = i + 1 < nombre.Length && char.IsLower(nombre[i + 1]);
                var dentroDeSigla = i > 0 && char.IsUpper(nombre[i - 1]) && siguienteEsMinuscula;
                if (i > 0 && nombre[i - 1] != '_' && (anteriorEsMinuscula || dentroDeSigla))
                {
                    sb.Append('_');
                }
                sb.Append(char.ToLowerInvariant(c));
            }
            else
            {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }
}
