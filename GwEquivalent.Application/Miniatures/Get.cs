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

public static class Get
{
    public record Request
    {
        [FromRoute]
        public Guid ArmyId { get; init; }
    }
    public record Result
    {
        public  Guid Id { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        public string Image { get; init; }
        public ArmyDto Army { get; init; }
    }

    public record ArmyDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; }

    }

    public sealed class validator : AbstractValidator<Request>
    {
        public validator()
        {
            RuleFor(x => x.ArmyId)
                .NotEmpty();
        }
    }

    public class Handler : IEndpoint<Result>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapGet("/{ArmyId}", Handle)
                .WithName("GwEquivalent: get all miniatures")
                .WithSummary("Get all miniatures")
                .Produces<IEnumerable<Result>>();
        }
        public async static Task<IResult> Handle(
            [AsParameters] Request request,
            IDataContext dataContext,
            CancellationToken cancelationToken)
        {
            var miniatures = await dataContext.Set<Miniature>()
                .Where (m => m.Army.Id == request.ArmyId)
                .OrderBy(m => m.Name)
                .Select(m => new Result
                {
                    Id = m.Id,
                    Name = m.Name,
                    Image = m.Image,
                    Description = m.Description,
                    Army = new ArmyDto
                    {
                        Id = m.Army.Id,
                        Name = m.Army.Name,
                    }
                })
                .ToListAsync(cancelationToken);

            return Results.Ok(miniatures);
        }
    }
}
