using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Infrastructure.Persistence.Configurations;

public sealed class SugerenciaIaConfiguration : IEntityTypeConfiguration<SugerenciaIa>
{
    public void Configure(EntityTypeBuilder<SugerenciaIa> builder)
    {
        builder.ToTable("sugerencias_ia");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Tipo).HasConversion<short>();
        builder.Property(x => x.Entrada).IsRequired();
        builder.Property(x => x.SalidaJson).HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.Modelo).HasMaxLength(SugerenciaIa.ModeloMaximo).IsRequired();
        builder.Property(x => x.ObjetivoId);
        builder.HasIndex(x => new { x.ProyectoId, x.Tipo });

        builder.HasOne<Proyecto>().WithMany().HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
    }
}
