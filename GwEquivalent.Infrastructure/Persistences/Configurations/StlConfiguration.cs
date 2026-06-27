using GwEquivalent.Domain.Entities.Stls;
using Microsoft.EntityFrameworkCore;


namespace GwEquivalent.Infrastructure.Persistences.Configurations;

internal class StlConfiguration : IEntityTypeConfiguration<Stl> 
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Stl> builder)
    {
        builder.HasKey(ep => ep.Id);

        builder.Property(ep => ep.ImagePath)
            .IsRequired();

        builder.HasOne(ep => ep.Miniature)
            .WithMany(m => m.Stls)
            .HasForeignKey(ep => ep.MiniatureId);
    }
}
