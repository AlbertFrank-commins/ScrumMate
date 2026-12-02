using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Sprints;

/// <summary>Pasos repetidos de los casos de uso de sprints.</summary>
internal static class SprintsComun
{
    /// <summary>RN-03: crear, planificar, iniciar y cerrar sprints es del Scrum Master.</summary>
    public static readonly IReadOnlyCollection<RolProyecto> SoloScrumMaster = [RolProyecto.ScrumMaster];

    public static async Task<Sprint> ObtenerSprintAsync(ISprintRepository sprints, Guid sprintId, bool conHistorias, CancellationToken ct)
    {
        var sprint = conHistorias
            ? await sprints.ObtenerConHistoriasAsync(sprintId, ct)
            : await sprints.ObtenerPorIdAsync(sprintId, ct);

        return sprint ?? throw new NoEncontradoException("Sprint", sprintId);
    }

    /// <summary>La historia debe existir y ser del mismo proyecto que el sprint (si no, 404).</summary>
    public static async Task<Historia> ObtenerHistoriaDelProyectoAsync(IHistoriaRepository historias, Guid historiaId, Guid proyectoId, CancellationToken ct)
    {
        var historia = await historias.ObtenerPorIdAsync(historiaId, ct);
        if (historia is null || historia.ProyectoId != proyectoId)
        {
            throw new NoEncontradoException("Historia", historiaId);
        }

        return historia;
    }
}
