using GwEquivalent.Domain.Entities.Miniatures;


namespace GwEquivalent.Domain.Entities.Stls;

public class Stl
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImagePath { get; set; }
    public string StlUrl { get; set; }
    public string? Description { get; set; }
    public Miniature Miniature { get; set; }
    public Guid MiniatureId { get; set; }
}
