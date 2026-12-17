using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Armies;
using GwEquivalent.Domain.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Application.Armies;

public static class Update
{
    public record Result
    {
        public string Name { get; init; }
        public string Description { get; init; }
        public EFaction Faction { get; init; }
        public  Guid UniverseId { get; init; }
    }

    public sealed class Validator : AbstractValidator<Result>
    {
        public Validator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Army name is required.");

        }
    }

    public class Handler : IEndpoint<Result>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapPut("/{armyId}", Handle)
                .WithName("GwEquivalent: update army")
                .WithSummary("Update an army")
                .RequireAuthorization()
                .Produces<IEnumerable<Result>>();
        }

        public async static Task<IResult> Handle(
            Result result,
            [FromRoute] Guid armyId,
            IDataContext context,
            CancellationToken cancellationToken)
        {
            var army = await context.Set<Army>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == armyId, cancellationToken);

            if (army is null)
            {
                return Results.NotFound();
            }

            army.Name = result.Name;
            army.Description = result.Description;
            army.Faction = result.Faction;
            army.UniverseId = result.UniverseId;

            context.Set<Army>().Update(army);

            await context.SaveChangesAsync(cancellationToken);

            return Results.Ok();
        }
    }
}
