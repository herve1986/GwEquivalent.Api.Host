using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Miniatures;
using GwEquivalent.Domain.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Application.Miniatures;

public static class Get
{
    public record Result
    {
        public  Guid Id { get; init; }
        public string Name { get; init; }
        public string Image { get; init; }
        public ArmyDto Army { get; init; }
    }

    public record ArmyDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public EGame Game { get; init; }

    }

    public sealed class validator : AbstractValidator<Result>
    {
        public validator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty();
        }
    }

    public class Handler : IEndpoint<Result>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapGet("/", Handle)
                .WithName("GwEquivalent: get all miniatures")
                .WithSummary("Get all miniatures")
                .Produces<IEnumerable<Result>>();
        }
        public async static Task<IResult> Handle(
            IDataContext dataContext,
            CancellationToken cancelationToken)
        {
            var miniatures = await dataContext.Set<Miniature>()
                .OrderBy(m => m.Name)
                .Select(m => new Result
                {
                    Id = m.Id,
                    Name = m.Name,
                    Image = m.Image,
                    Army = new ArmyDto
                    {
                        Id = m.Army.Id,
                        Name = m.Army.Name,
                        Game = m.Army.Game
                    }
                })
                .ToListAsync(cancelationToken);

            return Results.Ok(miniatures);
        }
    }
}
