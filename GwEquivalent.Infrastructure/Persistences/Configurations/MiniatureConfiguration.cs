

using GwEquivalent.Domain.Entities.Miniatures;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Infrastructure.Persistences.Configurations;

public class MiniatureConfiguration : IEntityTypeConfiguration<Miniature>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Miniature> builder)
    {
        builder.HasKey(m => m.Id);

        builder.HasOne(m => m.Army)
            .WithMany(a => a.Miniatures)
            .HasForeignKey(m => m.ArmyId);
    }
}
