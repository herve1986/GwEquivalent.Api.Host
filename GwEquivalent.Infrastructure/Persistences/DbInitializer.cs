using GwEquivalent.Domain.Entities.Armies;
using GwEquivalent.Domain.Entities.Quotes;
using GwEquivalent.Domain.Entities.Universes;
using GwEquivalent.Domain.Entities.Users;
using GwEquivalent.Domain.Enums;
using Microsoft.AspNet.Identity;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Infrastructure.Persistences;

public class DbInitializer
{
    public static void Initialize(DbContext context)
    {
        //context.Database.EnsureDeleted();
        //context.Database.EnsureCreated();
        context.Database.Migrate();

        if (context.Set<Universe>().Any())
        {
            return;
        }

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

        // armies,miniatures, stls
        var army1 = new Army
        {
            Name = "Death Guard",
            Description = "The Death Guard are a Chaos Space Marine Legion dedicated to Nurgle, the Plague God",
            Faction = EFaction.Chaos,
        };
        var plagueMarines = army1.AddMiniature(
            name: "Plague Marine",
            description: "Un mec qui sens pas bon",
            image: "/Uploads/ImagesDev/d79f7c16-f6cb-4140-a735-6e6256693a80.webp"
        );
        plagueMarines.AddStl(
            name: "Plague Marine",
            description: "Un mec qui sens pas bon",
            imagePath: "/Uploads/ImagesDev/c5e08f32-663c-4f16-8e04-cf9fdd99ebc6.jpg",
            stlUrl : "https://www.warhammer.com/fr-FR/home"
        );

        var army2 = new Army
        {
            Name = "Adeptus Custodes",
            Description = "The Adeptus Custodes are the elite warriors of the Imperium",
            Faction = EFaction.Imperium,
        };
        var custodianGuard =army2.AddMiniature(
            name: "Custodian Guard",
            description: "Un mec en or",
            image: "/Uploads/ImagesDev/d79f7c16-f6cb-4140-a735-6e6256693a80.webp"
        );
        custodianGuard.AddStl(
            name: "Custodian Guard",
            description: "Un mec en or",
            imagePath: "/Uploads/ImagesDev/c5e08f32-663c-4f16-8e04-cf9fdd99ebc6.jpg",
            stlUrl: "https://www.warhammer.com/fr-FR/home"
        );

        var armyXenos = new Army
        {
            Name = "Necron",
            Description = "Robot qui rez",
            Faction = EFaction.Xenos,
        };
        var guerrierNecron =armyXenos.AddMiniature(
            name: "Guerrier Necron",
            description: "Un mec en métal",
            image: "/Uploads/ImagesDev/d79f7c16-f6cb-4140-a735-6e6256693a80.webp"
        );
        guerrierNecron.AddStl(
            name: "Guerrier Nécron",
            description: "Robot qui rez",
            imagePath: "/Uploads/ImagesDev/c5e08f32-663c-4f16-8e04-cf9fdd99ebc6.jpg",
            stlUrl: "https://www.warhammer.com/fr-FR/home"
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
        var liberator = army3.AddMiniature(
            name: "Liberator",
            description: "Un mec en or",
            image: "/Uploads/ImagesDev/d79f7c16-f6cb-4140-a735-6e6256693a80.webp"
        );
        liberator.AddStl(
            name: "Liberator",
            description: "Un mec en or",
            imagePath: "/Uploads/ImagesDev/c5e08f32-663c-4f16-8e04-cf9fdd99ebc6.jpg",
            stlUrl: "https://www.warhammer.com/fr-FR/home"
        );

        var army4 = new Army
        {
            Name = "Blades of Khorne",
            Description = "The Blades of Khorne are a Chaos faction dedicated to the Blood God, Khorne",
            Faction = EFaction.Chaos,
        };
        var bloodWarrior = army4.AddMiniature(
            name: "Blood Warrior",
            description: "Un mec en rouge",
            image: "/Uploads/ImagesDev/d79f7c16-f6cb-4140-a735-6e6256693a80.webp"
        );
        bloodWarrior.AddStl(
            name: "Blood Warriors",
            description: "Un mec en rouge",
            imagePath: "/Uploads/ImagesDev/c5e08f32-663c-4f16-8e04-cf9fdd99ebc6.jpg",
            stlUrl: "https://www.warhammer.com/fr-FR/home"
        );

        var armyDeath = new Army
        {
            Name = "Nighthaunt",
            Description = "Ghost",
            Faction = EFaction.Mort,
        };
        var ladyOlynder = armyDeath.AddMiniature(
            name: "Lady Olynder",
            description: "La boss des ghosts",
            image: "/Uploads/ImagesDev/d79f7c16-f6cb-4140-a735-6e6256693a80.webp"
        );
        ladyOlynder.AddStl(
            name: "Lady Olynder",
            description: "La boss des ghosts",
            imagePath: "/Uploads/ImagesDev/c5e08f32-663c-4f16-8e04-cf9fdd99ebc6.jpg",
            stlUrl: "https://www.warhammer.com/fr-FR/home"
        );

        var armyDestruction = new Army
        {
            Name = "Orruk Warclan",
            Description = "All is green",
            Faction = EFaction.Destruction,
        };
        var mawcrosha = armyDestruction.AddMiniature(
            name: "Mawcrosha",
            description: "Des muscles vert",
            image: "/Uploads/ImagesDev/d79f7c16-f6cb-4140-a735-6e6256693a80.webp"
        );
        mawcrosha.AddStl(
            name: "Mawcrosha",
            description: "Des muscles vert",
            imagePath: "/Uploads/ImagesDev/c5e08f32-663c-4f16-8e04-cf9fdd99ebc6.jpg",
            stlUrl: "https://www.warhammer.com/fr-FR/home"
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
        var legionaires = army5.AddMiniature(
            name: "Legionaires",
            description: "Un mec avec des bionique",
            image: "/Uploads/ImagesDev/d79f7c16-f6cb-4140-a735-6e6256693a80.webp"
        );
        legionaires.AddStl(
            name: "Legionaires",
            description: "Un mec avec des bionique",
            imagePath: "/Uploads/ImagesDev/c5e08f32-663c-4f16-8e04-cf9fdd99ebc6.jpg",
            stlUrl: "https://www.warhammer.com/fr-FR/home"
        );

        var army6 = new Army
        {
            Name = "Emperor's Children",
            Description = "The Emperor's Children are a Chaos Space Marine Legion that follows the Primarch Fulgrim",
            Faction = EFaction.Traîtres,
        };
        var EcLegionaire = army6.AddMiniature(
            name: "Emperor's Children Legionary",
            description: "Un mec en rose",
            image: "/Uploads/ImagesDev/d79f7c16-f6cb-4140-a735-6e6256693a80.webp"
        );
        EcLegionaire.AddStl(
            name: "Emperor's Children Legionary",
            description: "Un mec en rose",
            imagePath: "/Uploads/ImagesDev/c5e08f32-663c-4f16-8e04-cf9fdd99ebc6.jpg",
            stlUrl: "https://www.warhammer.com/fr-FR/home"
        );

        universe3.AddArmy(army5);
        universe3.AddArmy(army6);

        // users
        var passwordHasher = new PasswordHasher();

        var user1 = new User
        {
            FirstName = "Troll",
            LastName = "King",
            Username = "TrollKing",
            PasswordHash = "Troll123@",
            Avatar = "/Uploads/ImagesDev/c5e08f32-663c-4f16-8e04-cf9fdd99ebc6.jpg"
        };
        user1.PasswordHash = passwordHasher.HashPassword("Troll123@");

        var user2 = new User
        {
            FirstName = "AlphaLegion",
            LastName = "AlphaLegion",
            Username = "AlphariusOmegon",
            Avatar = "/Uploads/ImagesDev/c5e08f32-663c-4f16-8e04-cf9fdd99ebc6.jpg"
        };
        user2.PasswordHash = passwordHasher.HashPassword("Alpharius123@");

        context.Set<User>().AddRange(user1, user2);

        // Quotes
        var quote1 = new Quote
        {
            Text = "Vous craignez la mort. Moi, je lui ai donné un royaume.",
            Author = "Mortarion",
            UniverseId = universe1.Id
        };

        var quote2 = new Quote
        {
            Text = "Nous ne combattons pas pour la gloire. Nous combattons parce que l’Empereur doit survivre.",
            Author = "Adeptus Custodes",
            UniverseId = universe1.Id
        };

        var quote3 = new Quote
        {
            Text = "La vie est une erreur temporaire. Nous sommes sa correction.",
            Author = "Nécron",
            UniverseId = universe1.Id
        };

        var quote4 = new Quote
        {
            Text = "Forgés par l’orage, brisés par la guerre, reforgés pour la victoire.",
            Author = "Stormcast Eternals",
            UniverseId = universe2.Id
        };

        var quote5 = new Quote
        {
            Text = "Le sang parle plus fort que les prières.",
            Author = "Blades of Khorne",
            UniverseId = universe2.Id
        };

        var quote6 = new Quote
        {
            Text = "Nous sommes les regrets que les vivants refusent d’enterrer.",
            Author = "Nighthaunt",
            UniverseId = universe2.Id
        };

        var quote7 = new Quote
        {
            Text = "On n’a pas besoin d’un plan quand on a assez de haches.",
            Author = "Orruk Warclan",
            UniverseId = universe2.Id
        };

        var quote8 = new Quote
        {
            Text = "La faiblesse est une infection. Le fer est son remède.",
            Author = "Iron Hands",
            UniverseId = universe3.Id
        };

        var quote9 = new Quote
        {
            Text = "La perfection n’est pas un but. C’est une obsession.",
            Author = "Emperor's Children",
            UniverseId = universe3.Id
        };

        context.Set<Quote>().AddRange(
            quote1,
            quote2,
            quote3,
            quote4,
            quote5,
            quote6,
            quote7,
            quote8,
            quote9
        );

        context.SaveChanges();
    }
}
