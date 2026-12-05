using Microsoft.EntityFrameworkCore;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Infrastructure.Persistence.Repositories;

public sealed class SugerenciaIaRepository : ISugerenciaIaRepository
{
    private readonly AppDbContext _db;

    public SugerenciaIaRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<SugerenciaIa?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.SugerenciasIa.FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task AgregarAsync(SugerenciaIa sugerencia, CancellationToken ct = default) =>
        await _db.SugerenciasIa.AddAsync(sugerencia, ct);
}
