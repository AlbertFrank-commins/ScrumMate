using Microsoft.EntityFrameworkCore;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Infrastructure.Persistence.Repositories;

public sealed class EpicaRepository : IEpicaRepository
{
    private readonly AppDbContext _db;

    public EpicaRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Epica?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Epicas.FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<IReadOnlyList<Epica>> ListarPorProyectoAsync(Guid proyectoId, CancellationToken ct = default) =>
        await _db.Epicas.Where(e => e.ProyectoId == proyectoId).OrderBy(e => e.Titulo).ToListAsync(ct);

    public async Task AgregarAsync(Epica epica, CancellationToken ct = default) =>
        await _db.Epicas.AddAsync(epica, ct);
}
