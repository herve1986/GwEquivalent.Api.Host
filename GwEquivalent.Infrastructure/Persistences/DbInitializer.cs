using GwEquivalent.Domain.Entities.Armies;
using GwEquivalent.Domain.Entities.Miniatures;
using GwEquivalent.Domain.Entities.Universes;
using GwEquivalent.Domain.Entities.Users;
using GwEquivalent.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace GwEquivalent.Infrastructure.Persistences;

public class DbInitializer
{
    public static void Initialize(DbContext context)
    {
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        //Universe
        var universe1 = new Universe
        {
            Name = "Warhammer 40,000",
            Tag = "40K",
            Description = "Warhammer 40,000 is a tabletop miniature wargame produced by Games Workshop",
        };

        var universe2 = new Universe
        {
            Name = "Age of Sigmar",
            Tag = "AoS",
            Description = "Warhammer Age of Sigmar is a tabletop miniature wargame produced by Games Workshop",
        };

        var universe3 = new Universe
        {
            Name = "Horus Heresy",
            Tag = "HH",
            Description = "The Horus Heresy is a major event in the Warhammer 40,000 universe, detailing the civil war that nearly destroyed the Imperium of Man",
        };
        context.Set<Universe>().AddRange(universe1, universe2, universe3);

        // armies and miniatures
        var army1 = new Army
        {
            Name = "Death Guard",
            Description = "The Death Guard are a Chaos Space Marine Legion dedicated to Nurgle, the Plague God",
            Faction = EFaction.Chaos,
        };
        army1.AddMiniature(
            name: "Plague Marine",
            description: "Un mec qui sens pas bon",
            image: null
        );

        var army2 = new Army
        {
            Name = "Adeptus Custodes",
            Description = "The Adeptus Custodes are the elite warriors of the Imperium",
            Faction = EFaction.Imperium,
        };
        army2.AddMiniature(
            name: "Custodian Guard",
            description: "Un mec en or",
            image: null
        );

        var armyXenos = new Army
        {
            Name = "Necron",
            Description = "Robot qui rez",
            Faction = EFaction.Xenos,
        };
        armyXenos.AddMiniature(
            name: "Guerrier Necron",
            description: "Un mec en métal",
            image: null
        );

        universe1.AddArmy(army1);
        universe1.AddArmy(army2);
        universe1.AddArmy(armyXenos);

        var army3 = new Army
        {
            Name = "Stormcast Eternals",
            Description = "The Stormcast Eternals are the immortal warriors of Sigmar, reforged from the souls of heroes",
            Faction = EFaction.Ordre,
        };
        army3.AddMiniature(
            name: "Liberator",
            description: "Un mec en or",
            image: null
        );

        var army4 = new Army
        {
            Name = "Blades of Khorne",
            Description = "The Blades of Khorne are a Chaos faction dedicated to the Blood God, Khorne",
            Faction = EFaction.Chaos,
        };
        army4.AddMiniature(
            name: "Blood Warrior",
            description: "Un mec en rouge",
            image: null
        );

        var armyDeath = new Army
        {
            Name = "Nighthaunt",
            Description = "Ghost",
            Faction = EFaction.Mort,
        };
        armyDeath.AddMiniature(
            name: "Lady Olynder",
            description: "La boss des ghost",
            image: null
        );

        var armyDestruction = new Army
        {
            Name = "Orruk Warclan",
            Description = "All is green",
            Faction = EFaction.Destruction,
        };
        armyDeath.AddMiniature(
            name: "Mawcrosha",
            description: "Des muscles vert",
            image: null
        );

        universe2.AddArmy(army3);
        universe2.AddArmy(army4);
        universe2.AddArmy(armyDeath);
        universe2.AddArmy(armyDestruction);


        var army5 = new Army
        {
            Name = "Iron Hand",
            Description = "La chair est faible",
            Faction = EFaction.Loyalistes,
        };
        army5.AddMiniature(
            name: "Sons of Horus Legionary",
            description: "Un mec avec des bionique",
            image: null
        );

        var army6 = new Army
        {
            Name = "Emperor's Children",
            Description = "The Emperor's Children are a Chaos Space Marine Legion that follows the Primarch Fulgrim",
            Faction = EFaction.Traîtres,
        };
        army6.AddMiniature(
            name: "Emperor's Children Legionary",
            description: "Un mec en rose",
            image: null
        );
        universe3.AddArmy(army5);
        universe3.AddArmy(army6);

        // users
        var user1 = new User
        {
            FirstName = "Troll",
            LastName = "King",
            Username = "TrollKing",
            PasswordHash = "Troll123@"
        };

        var user2 = new User
        {
            FirstName = "Alpharius",
            LastName = "Omegon",
            Username = "ALpha Legion",
            PasswordHash = "Alpharius123@"
        };

        context.Set<User>().AddRange(user1, user2);

        context.SaveChanges();
    }
}
