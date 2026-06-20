using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Miniatures;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Application.Miniatures;

public static class Update
{
    public record Result
    {
        public string Name { get; init; }
        public Guid? ArmyId { get; init; }
    }

    public sealed class validator : AbstractValidator<Result>
    {
        public validator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        }
    }

    public class Handler : IEndpoint<Result>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapPut("/{miniatureId}", Handle)
                .WithName("GwEquivalent: update miniature")
                .WithSummary("Update a miniature by id")
                .Produces<IEnumerable<Result>>();
        }

        public async static Task<IResult> Handle(
            Result result,
            [FromRoute] Guid miniatureId,
            IDataContext dataContext,
            CancellationToken cancellationToken)
        {
            var miniature = await dataContext.Set<Miniature>()
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == miniatureId, cancellationToken);

            if (miniature is null)
            {
                return Results.NotFound($"Aucune fig trouvée pour l'ID {miniatureId}");
            }

            miniature.Name = result.Name;
            miniature.ArmyId = result.ArmyId ?? miniature.ArmyId;

            await dataContext.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
