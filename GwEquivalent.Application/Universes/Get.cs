using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Universes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Application.Universes;

public class Get
{
    public record Result
    {
        public Guid UniverseId { get; init; }
        public string UniverseName { get; init; }
        public string  Tag { get; init; }
        public string Description { get; init; }
    }


    public sealed class Validator : AbstractValidator<Result>
    {
        public Validator()
        {
           // no special validation
        }
    }


    public class Handler : IEndpoint<Result>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapGet("/", Handle)
                .WithName("GwEquivalent: get all universes")
                .WithSummary("Get all universes")
                .Produces<IEnumerable<Result>>();
        }

        public async static Task<IResult> Handle(
            IDataContext dataContext,
            CancellationToken cancelationToken)
        {
            var universes = await dataContext.Set<Universe>()
                .OrderBy(u => u.Name)
                .Select(u => new Result
                {
                    UniverseId = u.Id,
                    UniverseName = u.Name,
                    Tag = u.Tag,
                    Description = u.Description
                })
                .ToListAsync(cancelationToken);

            return Results.Ok(universes);
        }
    }
}
