namespace ScrumMate.Application.Common.Exceptions;

/// <summary>El recurso ya existe o choca con otro (por ejemplo, un correo repetido). La API responde 409.</summary>
public sealed class ConflictoException : Exception
{
    public ConflictoException(string mensaje) : base(mensaje) { }
}
