using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Infrastructure.Persistence.Configurations;

public sealed class EpicaConfiguration : IEntityTypeConfiguration<Epica>
{
    public void Configure(EntityTypeBuilder<Epica> builder)
    {
        builder.ToTable("epicas");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Titulo).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Color).HasMaxLength(7).IsRequired();
    }
}
