namespace ScrumMate.Application.Common.Exceptions;

/// <summary>Correo o contraseña incorrectos. La API responde 401 sin decir cuál de los dos falló.</summary>
public sealed class CredencialesInvalidasException : Exception
{
    public CredencialesInvalidasException() : base("Correo o contraseña incorrectos.") { }
}
