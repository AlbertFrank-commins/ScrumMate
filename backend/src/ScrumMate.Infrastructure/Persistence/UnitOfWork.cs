using Microsoft.EntityFrameworkCore;
using Npgsql;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Common;

namespace ScrumMate.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private const string IndiceUnSprintActivo = "ux_sprints_un_activo_por_proyecto";

    private readonly AppDbContext _db;

    public UnitOfWork(AppDbContext db)
    {
        _db = db;
    }

    public async Task<int> GuardarCambiosAsync(CancellationToken ct = default)
    {
        try
        {
            return await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: IndiceUnSprintActivo
        })
        {
            // RN-01: dos peticiones iniciaron un sprint a la vez y la base de datos frenó la segunda.
            throw new ReglaNegocioException(ReglasNegocio.UnSprintActivo,
                "El proyecto ya tiene un sprint activo. Ciérralo antes de iniciar otro.");
        }
    }
}
