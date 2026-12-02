using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Backlog;

/// <summary>Pasos repetidos de los casos de uso del backlog.</summary>
internal static class BacklogComun
{
    /// <summary>RN-02: crear, editar, priorizar y eliminar historias es del Product Owner.</summary>
    public static readonly IReadOnlyCollection<RolProyecto> SoloProductOwner = [RolProyecto.ProductOwner];

    /// <summary>La épica debe existir y ser del mismo proyecto que la historia.</summary>
    public static async Task ValidarEpicaAsync(IEpicaRepository epicas, Guid? epicaId, Guid proyectoId, CancellationToken ct)
    {
        if (epicaId is null)
        {
            return;
        }

        var epica = await epicas.ObtenerPorIdAsync(epicaId.Value, ct);
        if (epica is null || epica.ProyectoId != proyectoId)
        {
            throw new NoEncontradoException("Épica", epicaId.Value);
        }
    }

    public static async Task<Historia> ObtenerHistoriaAsync(IHistoriaRepository historias, Guid historiaId, bool conCriterios, CancellationToken ct)
    {
        var historia = conCriterios
            ? await historias.ObtenerConCriteriosAsync(historiaId, ct)
            : await historias.ObtenerPorIdAsync(historiaId, ct);

        return historia ?? throw new NoEncontradoException("Historia", historiaId);
    }
}
