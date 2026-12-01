using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Infrastructure.Persistence.Configurations;

public sealed class CriterioAceptacionConfiguration : IEntityTypeConfiguration<CriterioAceptacion>
{
    public void Configure(EntityTypeBuilder<CriterioAceptacion> builder)
    {
        builder.ToTable("criterios_aceptacion");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Dado).IsRequired();
        builder.Property(x => x.Cuando).IsRequired();
        builder.Property(x => x.Entonces).IsRequired();
    }
}
