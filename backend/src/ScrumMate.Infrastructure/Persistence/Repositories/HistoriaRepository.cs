using Microsoft.EntityFrameworkCore;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Infrastructure.Persistence.Repositories;

public sealed class HistoriaRepository : IHistoriaRepository
{
    private readonly AppDbContext _db;

    public HistoriaRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Historia?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Historias.FirstOrDefaultAsync(h => h.Id == id, ct);

    public Task<Historia?> ObtenerConCriteriosAsync(Guid id, CancellationToken ct = default) =>
        _db.Historias.Include(h => h.Criterios).FirstOrDefaultAsync(h => h.Id == id, ct);

    public Task<CriterioAceptacion?> ObtenerCriterioPorIdAsync(Guid criterioId, CancellationToken ct = default) =>
        _db.CriteriosAceptacion.FirstOrDefaultAsync(c => c.Id == criterioId, ct);

    public async Task<IReadOnlyList<Historia>> ListarBacklogAsync(Guid proyectoId, CancellationToken ct = default) =>
        await _db.Historias
            .Where(h => h.ProyectoId == proyectoId)
            .OrderBy(h => h.OrdenBacklog)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Historia>> ListarPorSprintAsync(Guid sprintId, CancellationToken ct = default) =>
        await _db.Historias
            .Where(h => h.SprintId == sprintId)
            .OrderBy(h => h.OrdenBacklog)
            .ToListAsync(ct);

    public async Task<IReadOnlyDictionary<EstadoHistoria, int>> ContarPorEstadoAsync(Guid proyectoId, CancellationToken ct = default) =>
        await _db.Historias
            .Where(h => h.ProyectoId == proyectoId)
            .GroupBy(h => h.Estado)
            .Select(g => new { Estado = g.Key, Cantidad = g.Count() })
            .ToDictionaryAsync(x => x.Estado, x => x.Cantidad, ct);

    public async Task<int> SiguienteOrdenAsync(Guid proyectoId, CancellationToken ct = default) =>
        (await _db.Historias.Where(h => h.ProyectoId == proyectoId).MaxAsync(h => (int?)h.OrdenBacklog, ct) ?? 0) + 1;

    public async Task AgregarAsync(Historia historia, CancellationToken ct = default) =>
        await _db.Historias.AddAsync(historia, ct);

    public void Eliminar(Historia historia) => _db.Historias.Remove(historia);
}
