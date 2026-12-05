using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Infrastructure.Persistence.Configurations;

public sealed class SprintConfiguration : IEntityTypeConfiguration<Sprint>
{
    public void Configure(EntityTypeBuilder<Sprint> builder)
    {
        builder.ToTable("sprints", t =>
        {
            t.HasCheckConstraint("ck_sprints_fechas", "fecha_fin > fecha_inicio");
            t.HasCheckConstraint("ck_sprints_puntos_al_cierre", "puntos_comprometidos_al_cierre IS NULL OR puntos_comprometidos_al_cierre >= 0");
        });
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Nombre).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Estado).HasConversion<short>();
        builder.Property(x => x.PuntosComprometidosAlCierre);
        builder.Navigation(x => x.Historias).UsePropertyAccessMode(PropertyAccessMode.Field);

        // RN-01: un solo sprint activo por proyecto (EstadoSprint.Activo = 1).
        builder.HasIndex(x => x.ProyectoId)
            .IsUnique()
            .HasFilter("estado = 1")
            .HasDatabaseName("ux_sprints_un_activo_por_proyecto");
    }
}
