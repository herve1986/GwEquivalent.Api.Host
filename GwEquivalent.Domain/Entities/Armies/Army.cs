using GwEquivalent.Domain.Entities.Miniatures;
using GwEquivalent.Domain.Entities.Quotes;
using GwEquivalent.Domain.Entities.Universes;
using GwEquivalent.Domain.Enums;

namespace GwEquivalent.Domain.Entities.Armies;

public class Army
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public EFaction? Faction { get; set; }
    public Guid UniverseId { get; set; }
    public Universe Universe { get; set; }
    public ICollection<Miniature> Miniatures { get; set; } = new HashSet<Miniature>();

    public Miniature AddMiniature( string name, string? image, string? description)
    {
        var miniature = new Miniature
        {
            Name = name,
            Description = description,
            Image = image,
        };

        Miniatures.Add(miniature);

        return miniature;
    }
}


