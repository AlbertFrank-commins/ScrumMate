using Microsoft.EntityFrameworkCore;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Infrastructure.Persistence.Repositories;

public sealed class ProyectoRepository : IProyectoRepository
{
    private readonly AppDbContext _db;

    public ProyectoRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Proyecto?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Proyectos.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<Proyecto?> ObtenerConMiembrosAsync(Guid id, CancellationToken ct = default) =>
        _db.Proyectos
            .Include(p => p.Miembros).ThenInclude(m => m.Usuario)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Proyecto>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken ct = default) =>
        await _db.Proyectos
            .Include(p => p.Miembros)
            .Where(p => p.Miembros.Any(m => m.UsuarioId == usuarioId))
            .OrderBy(p => p.Nombre)
            .ToListAsync(ct);

    public async Task AgregarAsync(Proyecto proyecto, CancellationToken ct = default) =>
        await _db.Proyectos.AddAsync(proyecto, ct);

    public void Eliminar(Proyecto proyecto) => _db.Proyectos.Remove(proyecto);
}
