namespace ScrumMate.Application.Common.Interfaces;

/// <summary>Datos del usuario autenticado, leídos del JWT.</summary>
public interface IUsuarioActual
{
    /// <summary>Id del usuario (claim "sub"). Lanza excepción si no hay sesión.</summary>
    Guid Id { get; }

    bool EstaAutenticado { get; }
}
