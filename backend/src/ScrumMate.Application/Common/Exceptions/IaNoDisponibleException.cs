namespace ScrumMate.Application.Common.Exceptions;

/// <summary>
/// No se pudo hablar con el modelo de IA: Ollama apagado, modelo sin descargar o tiempo agotado.
/// La API responde 503 y el resto de ScrumMate sigue funcionando.
/// </summary>
public sealed class IaNoDisponibleException : Exception
{
    public IaNoDisponibleException(string mensaje, Exception? causa = null) : base(mensaje, causa) { }
}
