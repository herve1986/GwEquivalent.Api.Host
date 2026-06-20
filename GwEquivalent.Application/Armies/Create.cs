

using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Armies;
using GwEquivalent.Domain.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace GwEquivalent.Application.Armies;

public static class Create
{
    public record Request
    {
        public string Name { get; init; }
        public EGame Game { get; init; }
    }

    public sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Game).IsInEnum();
        }
    }


    public class Handler : IEndpoint<Request>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapPost("/", Handle)
                .WithName("GwEquivalent: create army")
                .WithSummary("Create a new army")
                .Produces<IEnumerable<Request>>();
        }

        public async static Task<IResult> Handle(
            Request request,
            IDataContext context,
            CancellationToken cancellationToken)
        {
            var army = new Army
            {
                Game = request.Game,
                Name = request.Name 
            };

            await context.Set<Army>().AddAsync(army,cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return Results.Ok(army);
        }
    }
}
