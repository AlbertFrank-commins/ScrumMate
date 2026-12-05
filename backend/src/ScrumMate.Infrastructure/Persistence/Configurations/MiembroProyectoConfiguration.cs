using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Infrastructure.Persistence.Configurations;

public sealed class MiembroProyectoConfiguration : IEntityTypeConfiguration<MiembroProyecto>
{
    public void Configure(EntityTypeBuilder<MiembroProyecto> builder)
    {
        builder.ToTable("miembros_proyecto");
        builder.HasKey(x => new { x.ProyectoId, x.UsuarioId });

        builder.Property(x => x.Rol).HasConversion<short>();

        builder.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Cascade);
    }
}
