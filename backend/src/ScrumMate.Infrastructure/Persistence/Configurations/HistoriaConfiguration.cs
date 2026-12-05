using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Infrastructure.Persistence.Configurations;

public sealed class HistoriaConfiguration : IEntityTypeConfiguration<Historia>
{
    public void Configure(EntityTypeBuilder<Historia> builder)
    {
        builder.ToTable("historias", t =>
            t.HasCheckConstraint("ck_historias_puntos_fibonacci", "puntos IS NULL OR puntos IN (1, 2, 3, 5, 8, 13, 21)"));
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Prioridad).HasConversion<short>();
        builder.Property(x => x.Estado).HasConversion<short>();
        builder.Property(x => x.Puntos).HasColumnType("smallint");

        builder.HasOne<Proyecto>().WithMany().HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Epica>().WithMany().HasForeignKey(x => x.EpicaId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Sprint>().WithMany(s => s.Historias).HasForeignKey(x => x.SprintId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Usuario>().WithMany().HasForeignKey(x => x.AsignadoAId).OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(x => x.Criterios).WithOne().HasForeignKey(c => c.HistoriaId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Historial).WithOne().HasForeignKey(h => h.HistoriaId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Criterios).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(x => x.Historial).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new { x.ProyectoId, x.OrdenBacklog });
    }
}
