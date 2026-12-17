using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Armies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Application.Armies;

public static class Delete
{
    public record Request
    {
        [FromRoute]
        public Guid armyId { get; init; }
    }

    public sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x)
                .Must(x => x.armyId != Guid.Empty);
        }
    }

    public class Handler : IEndpoint<Request>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapDelete("/{armyId}", Handle)
                .WithName("GwEquivalent: delete army")
                .WithSummary("Delete an army")
                .RequireAuthorization();

        }
        public async static Task<IResult> Handle(
            [AsParameters] Request request,
            IDataContext context,
            CancellationToken cancellationToken)
        {
            var army = await context.Set<Army>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.armyId, cancellationToken);

            if (army is null)
            {
                return Results.NotFound();
            }

            context.Set<Army>().Remove(army);

            await context.SaveChangesAsync(cancellationToken);

            return Results.Ok();
        }
    }
}
