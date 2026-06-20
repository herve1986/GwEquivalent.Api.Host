
using GwEquivalent.Domain.Entities.Miniatures;

namespace GwEquivalent.Domain.Entities.EquivalantPictures;

public class EquivalentPicture
{
    public Guid Id { get; set; }
    public string ImagePath { get; set; }

    public Miniature Miniature { get; set; }
    public Guid MiniatureId { get; set; }
}
