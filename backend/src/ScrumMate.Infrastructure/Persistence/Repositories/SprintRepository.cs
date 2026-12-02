using Microsoft.EntityFrameworkCore;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Infrastructure.Persistence.Repositories;

public sealed class SprintRepository : ISprintRepository
{
    private readonly AppDbContext _db;

    public SprintRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Sprint?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Sprints.FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<Sprint?> ObtenerConHistoriasAsync(Guid id, CancellationToken ct = default) =>
        _db.Sprints.Include(s => s.Historias).FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<Sprint?> ObtenerActivoAsync(Guid proyectoId, CancellationToken ct = default) =>
        _db.Sprints.FirstOrDefaultAsync(s => s.ProyectoId == proyectoId && s.Estado == EstadoSprint.Activo, ct);

    /// <summary>Incluye las historias para calcular los puntos de cada sprint.</summary>
    public async Task<IReadOnlyList<Sprint>> ListarPorProyectoAsync(Guid proyectoId, CancellationToken ct = default) =>
        await _db.Sprints
            .AsNoTracking()
            .Include(s => s.Historias)
            .Where(s => s.ProyectoId == proyectoId)
            .OrderBy(s => s.FechaInicio)
            .ThenBy(s => s.Nombre)
            .ToListAsync(ct);

    public async Task AgregarAsync(Sprint sprint, CancellationToken ct = default) =>
        await _db.Sprints.AddAsync(sprint, ct);
}
