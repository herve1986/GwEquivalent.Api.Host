using GwEquivalent.Domain.Entities.Armies;
using GwEquivalent.Domain.Entities.Quotes;

namespace GwEquivalent.Domain.Entities.Universes;

public class Universe
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Tag { get; set; }
    public string ? Description { get; set; }
    public ICollection<Army> Armies { get; set; } = new HashSet<Army>();
    public ICollection<Quote> Quotes { get; set; } = new HashSet<Quote>();

    public Army AddArmy(Army army)
    {
        Armies.Add(army);
        return army;
    }


    public Quote AddQuote(string text, string? author)
    {
        var quote = new Quote
        {
            Text = text,
            Author = author,
        };

        Quotes.Add(quote);

        return quote;
    }
}
