using GwEquivalent.Domain.Entities.Quotes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace GwEquivalent.Infrastructure.Persistences.Configurations;

public class QuoteConfiguration : IEntityTypeConfiguration<Quote>
{
    public void Configure(EntityTypeBuilder<Quote> builder)
    {
        builder.HasKey(q => q.Id);
        builder.Property(q => q.Text)
            .IsRequired();
        builder.HasOne(q => q.Universe)
            .WithMany(u => u.Quotes)
            .HasForeignKey(q => q.UniverseId);
    }
}
