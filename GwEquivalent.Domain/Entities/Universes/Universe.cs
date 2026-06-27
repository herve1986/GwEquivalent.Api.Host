using GwEquivalent.Domain.Entities.Armies;

namespace GwEquivalent.Domain.Entities.Universes;

public class Universe
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Tag { get; set; }
    public string ? Description { get; set; }
    public ICollection<Army> Armies { get; set; } = new HashSet<Army>();

    public Army AddArmy(Army army)
    {
        Armies.Add(army);
        return army;
    }
}
