using ScrumMate.Domain.Common;

namespace ScrumMate.Domain.Entities;

/// <summary>Persona registrada en el sistema. Tabla: usuarios.</summary>
public class Usuario : EntidadBase
{
    public const int NombreMaximo = 100;
    public const int EmailMaximo = 150;

    public string Nombre { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    private Usuario() { } // EF Core

    /// <summary>Crea un usuario con el hash ya calculado por IPasswordHasher.</summary>
    public static Usuario Crear(string nombre, string email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("El hash de la contraseña es obligatorio.", nameof(passwordHash));
        }

        var usuario = new Usuario
        {
            Email = NormalizarEmail(email),
            PasswordHash = passwordHash,
        };
        usuario.CambiarNombre(nombre);
        return usuario;
    }

    public void CambiarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));
        }

        var limpio = nombre.Trim();
        if (limpio.Length > NombreMaximo)
        {
            throw new ArgumentException($"El nombre no puede superar {NombreMaximo} caracteres.", nameof(nombre));
        }

        Nombre = limpio;
    }

    /// <summary>Los correos se guardan y se buscan siempre en minúsculas y sin espacios.</summary>
    public static string NormalizarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("El correo es obligatorio.", nameof(email));
        }

        var normalizado = email.Trim().ToLowerInvariant();
        if (normalizado.Length > EmailMaximo || !normalizado.Contains('@'))
        {
            throw new ArgumentException("El correo no es válido.", nameof(email));
        }

        return normalizado;
    }
}
