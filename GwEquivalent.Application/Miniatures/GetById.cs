using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Armies;
using GwEquivalent.Domain.Entities.Miniatures;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Application.Miniatures;

public static class GetById
{
    public record Request
    {
        [FromRoute]
        public Guid MiniatureId { get; init; }
    }
    public record Result
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        public string Image { get; init; }
        public ArmyDto Army { get; init; }
    }

    public record ArmyDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public UniverseDto Universe { get; init; }

    }

    public record UniverseDto
    {
        public Guid UniverseId { get; init; }
    }

    public sealed class validator : AbstractValidator<Request>
    {
        public validator()
        {
            RuleFor(x => x.MiniatureId)
                .NotEmpty();
        }
    }

    public class Handler : IEndpoint<Result>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapGet("/GetById/{MiniatureId}", Handle)
                .WithName("GwEquivalent: get miniature by Id")
                .WithSummary("Get miniature by Id")
                .Produces<Result>();
        }
        public async static Task<IResult> Handle(
            [AsParameters] Request request,
            IDataContext dataContext,
            CancellationToken cancelationToken)
        {
            var miniature = await dataContext.Set<Miniature>()
                .Where(m => m.Id == request.MiniatureId)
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
                        Universe = new UniverseDto
                        {
                           UniverseId = m.Army.UniverseId
                        }
                    }
                })
                .SingleOrDefaultAsync(cancelationToken);

            return Results.Ok(miniature);
        }
    }
}
