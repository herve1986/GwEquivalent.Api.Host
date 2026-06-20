

using GwEquivalent.Domain.Entities.Armies;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Infrastructure.Persistences.Configurations;
internal class ArmyConfiguration : IEntityTypeConfiguration<Army>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Army> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Game)
            .IsRequired();
    }
}
