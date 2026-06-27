using GwEquivalent.Domain.Entities.Universes;

namespace GwEquivalent.Domain.Entities.Quotes;

public class Quote
{
    public Guid Id { get; set; }
    public string Text { get; set; }
    public string? Author { get; set; }
    public Guid UniverseId { get; set;  }
    public Universe Universe { get; set; }
}
