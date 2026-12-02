using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.Features.Sprints;

internal static class SprintsMapeos
{
    /// <summary>Los puntos se calculan con las historias cargadas del sprint.</summary>
    public static SprintDto ADto(this Sprint sprint) => new(
        sprint.Id,
        sprint.Nombre,
        sprint.Meta,
        sprint.FechaInicio,
        sprint.FechaFin,
        sprint.Estado,
        sprint.PuntosComprometidos(),
        sprint.PuntosCompletados());
}
