namespace ScrumMate.Application.Common.Exceptions;

/// <summary>El modelo respondió, pero no con el JSON esperado (ni tras el reintento). La API responde 502.</summary>
public sealed class RespuestaIaInvalidaException : Exception
{
    public RespuestaIaInvalidaException(string detalle) : base(detalle) { }
}
