using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Armies;
using GwEquivalent.Domain.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;


namespace GwEquivalent.Application.Armies;

public static class Get
{
    public record Result
    {
        public string Name { get; init; }

        public EGame Game { get; init; }
    }

    public sealed class Validator : AbstractValidator<Result>
    {
        public Validator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Game).IsInEnum();
        }
}

public class Handler : IEndpoint<Result>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapGet("/", Handle)
                .WithName("GwEquivalent: get all armies")
                .WithSummary("Get all armies")
                .Produces<IEnumerable<Result>>();
        }

        public async static Task<IResult> Handle(
            IDataContext dataContext,
            CancellationToken cancelationToken)
        {
            var armies = await dataContext.Set<Army>()
                .OrderBy(a => a.Game)
                .ThenByDescending(a => a.Name)
                .Select(a => new Result
                {
                    Name = a.Name,
                    Game = a.Game
                })
                .ToListAsync(cancelationToken);

            return Results.Ok(armies);
        }
    }
}
