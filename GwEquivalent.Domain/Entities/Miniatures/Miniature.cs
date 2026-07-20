using GwEquivalent.Domain.Entities.Armies;
using GwEquivalent.Domain.Entities.Stls;

namespace GwEquivalent.Domain.Entities.Miniatures;

public class Miniature
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Image { get; set; }
    public string? Description { get; set; }
    public Army Army { get; set; }
    public Guid ArmyId { get; set; }
    public ICollection<Stl> Stls { get; set; } = new List<Stl>();

    public Stl AddStl(string name, string description, string imagePath, string stlUrl)
    {
        var stl = new Stl
        {
            Name = name,
            Description = description,
            ImagePath = imagePath,
            StlUrl = stlUrl
        };

        Stls.Add(stl);

        return stl;
    }
}
