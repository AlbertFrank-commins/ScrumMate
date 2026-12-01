using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Infrastructure.Persistence.Configurations;

public sealed class HistorialEstadoConfiguration : IEntityTypeConfiguration<HistorialEstado>
{
    public void Configure(EntityTypeBuilder<HistorialEstado> builder)
    {
        builder.ToTable("historial_estados");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.EstadoAnterior).HasConversion<short>();
        builder.Property(x => x.EstadoNuevo).HasConversion<short>();

        builder.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.HistoriaId, x.Fecha });
    }
}
