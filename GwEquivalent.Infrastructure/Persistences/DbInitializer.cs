using GwEquivalent.Domain.Entities.Armies;
using GwEquivalent.Domain.Entities.Miniatures;
using GwEquivalent.Domain.Entities.Users;
using GwEquivalent.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Infrastructure.Persistences;

public class DbInitializer
{
    public static void Initialize(DbContext context)
    {
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();


        // armies and miniatures
        var army1 = new Army
        {
            Name = "Death Guard",
            Game = EGame._40k,
        };
        army1.AddMiniature(
            name: "Plague Marine",
            image: null
        );

        var army2 = new Army
        {
            Name = "Adeptus Custodes",
            Game = EGame._40k,
        };
        army2.AddMiniature(
            name: "Custodian Guard",
            image: null
        );

        var army3 = new Army
        {
            Name = "Stormcast Eternals",
            Game = EGame.AOS,
        };
        army3.AddMiniature(
            name: "Liberator",
            image: null
        );

        var army4 = new Army
        {
            Name = "Blades of Khorne",
            Game = EGame.AOS,
        };
        army4.AddMiniature(
            name: "Blood Warrior",
            image: null
        );

        var army5 = new Army
        {
            Name = "Sons of Horus",
            Game = EGame.HH,
        };
        army5.AddMiniature(
            name: "Sons of Horus Legionary",
            image: null
        );

        var army6 = new Army
        {
            Name = "Emperor's Children",
            Game = EGame.HH,
        };
        army6.AddMiniature(
            name: "Emperor's Children Legionary",
            image: null
        );

        context.Set<Army>().AddRange(army1, army2, army3, army4, army5, army6);


        // users
        var user1 = new User
        {
            FirstName = "Troll",
            LastName = "King",
            Password = "Troll123"
        };

        var user2 = new User
        {
            FirstName = "Alpharius",
            LastName = "Omegon",
            Password = "Alpharius123"
        };

        context.Set<User>().AddRange(user1, user2);

        context.SaveChanges();
    }
}
