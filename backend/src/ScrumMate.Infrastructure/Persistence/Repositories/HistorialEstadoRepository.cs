using Microsoft.EntityFrameworkCore;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Infrastructure.Persistence.Repositories;

public sealed class HistorialEstadoRepository : IHistorialEstadoRepository
{
    private readonly AppDbContext _db;

    public HistorialEstadoRepository(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>Cambios de estado de las historias que están en el sprint, del más antiguo al más reciente.</summary>
    public async Task<IReadOnlyList<HistorialEstado>> ListarPorSprintAsync(Guid sprintId, CancellationToken ct = default) =>
        await _db.HistorialEstados
            .AsNoTracking()
            .Where(h => _db.Historias.Any(x => x.Id == h.HistoriaId && x.SprintId == sprintId))
            .OrderBy(h => h.Fecha)
            .ToListAsync(ct);
}
