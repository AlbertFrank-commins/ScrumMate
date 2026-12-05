using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.Features.Ia;

/// <summary>Pasos repetidos de los casos de uso de IA.</summary>
internal static class IaComun
{
    /// <summary>Longitud máxima de la idea (historias) y de la pregunta (chat).</summary>
    public const int TextoMaximo = 2000;

    public static async Task<Proyecto> ObtenerProyectoAsync(IProyectoRepository proyectos, Guid proyectoId, CancellationToken ct) =>
        await proyectos.ObtenerPorIdAsync(proyectoId, ct) ?? throw new NoEncontradoException("Proyecto", proyectoId);
}
