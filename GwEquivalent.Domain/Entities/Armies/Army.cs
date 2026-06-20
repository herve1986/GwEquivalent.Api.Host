using GwEquivalent.Domain.Entities.Miniatures;
using GwEquivalent.Domain.Enums;
using static System.Net.Mime.MediaTypeNames;

namespace GwEquivalent.Domain.Entities.Armies;

public class Army
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public EGame Game { get; set; }
    public ICollection<Miniature> Miniatures { get; set; } = new HashSet<Miniature>();

    public Miniature AddMiniature( string name, string? image)
    {
        var miniature = new Miniature
        {
            Name = name,
            Image = image,
        };

        Miniatures.Add(miniature);

        return miniature;
    }
}


