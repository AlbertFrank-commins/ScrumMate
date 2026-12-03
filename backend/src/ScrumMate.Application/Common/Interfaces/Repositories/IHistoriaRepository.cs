using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Common.Interfaces;

/// <summary>Acceso a datos de Historia. Implementación en Infrastructure/Persistence/Repositories.</summary>
public interface IHistoriaRepository
{
    Task<Historia?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);
    Task<Historia?> ObtenerConCriteriosAsync(Guid id, CancellationToken ct = default);
    Task<CriterioAceptacion?> ObtenerCriterioPorIdAsync(Guid criterioId, CancellationToken ct = default);
    Task<IReadOnlyList<Historia>> ListarBacklogAsync(Guid proyectoId, CancellationToken ct = default);
    Task<IReadOnlyList<Historia>> ListarPorSprintAsync(Guid sprintId, CancellationToken ct = default);
    /// <summary>Cantidad de historias del proyecto por estado (backlog y sprints).</summary>
    Task<IReadOnlyDictionary<EstadoHistoria, int>> ContarPorEstadoAsync(Guid proyectoId, CancellationToken ct = default);
    Task<int> SiguienteOrdenAsync(Guid proyectoId, CancellationToken ct = default);
    Task AgregarAsync(Historia historia, CancellationToken ct = default);
    void Eliminar(Historia historia);
}
