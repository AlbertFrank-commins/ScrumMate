using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Infrastructure.Persistence.Configurations;

public sealed class ProyectoConfiguration : IEntityTypeConfiguration<Proyecto>
{
    public void Configure(EntityTypeBuilder<Proyecto> builder)
    {
        builder.ToTable("proyectos");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Nombre).HasMaxLength(120).IsRequired();

        builder.HasOne<Usuario>().WithMany().HasForeignKey(x => x.PropietarioId).OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Miembros).WithOne().HasForeignKey(m => m.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Epicas).WithOne().HasForeignKey(e => e.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Sprints).WithOne().HasForeignKey(s => s.ProyectoId).OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Miembros).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(x => x.Epicas).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(x => x.Sprints).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
