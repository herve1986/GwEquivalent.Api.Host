

using GwEquivalent.Domain.Entities.EquivalantPictures;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Infrastructure.Persistences.Configurations;

public class EquivalentPictureConfiguration : IEntityTypeConfiguration<EquivalentPicture>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<EquivalentPicture> builder)
    {
        builder.HasKey(ep => ep.Id);

        builder.Property(ep => ep.ImagePath)
            .IsRequired();

        builder.HasOne(ep => ep.Miniature)
            .WithMany(m => m.EquivalentPictures)
            .HasForeignKey(ep => ep.MiniatureId);
    }
}
