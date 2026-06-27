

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

public class GetById
{
    public record Request
    {
        [FromRoute]
        public Guid ArmyId { get; init; }
    }
    public record Result
    {
        public Guid ArmyId { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        public string Icon { get; init; }
        public EFaction? Faction { get; init; }
        public UniverseDto Universe { get; init; }
    }

    public record UniverseDto
    {
        public Guid UniverseId { get; init; }
        public string UniverseName { get; init; }
    }

    public sealed class Validator : AbstractValidator<Result>
    {
        public Validator()
        {
            // no special validator
        }
    }


    public class Handler : IEndpoint<Result>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapGet("/{ArmyId}", Handle)
                .WithName("GwEquivalent: get army by Id")
                .WithSummary("Get army by Id")
                .Produces<Result>();
        }

        public async static Task<IResult> Handle(
            [AsParameters] Request request,
            IDataContext dataContext,
            CancellationToken cancelationToken)
        {

            var armies = await dataContext.Set<Army>()
                .AsNoTracking()
                .Where(a => a.Id == request.ArmyId)
                .Select(a => new Result
                {
                    ArmyId = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    Icon = a.Icon,
                    Faction = a.Faction,
                    Universe = new UniverseDto
                    {
                        UniverseId = a.Universe.Id,
                        UniverseName = a.Universe.Name
                    }
                })
                .SingleOrDefaultAsync();

            return Results.Ok(armies);
        }
    }
}
