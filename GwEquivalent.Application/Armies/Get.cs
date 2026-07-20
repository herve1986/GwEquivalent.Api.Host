using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Armies;
using GwEquivalent.Domain.Entities.Universes;
using GwEquivalent.Domain.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;


namespace GwEquivalent.Application.Armies;

public static class Get
{
    public record Request
    {
        [FromQuery]
        public string? Search { get; init; }
    }
    public record Result
    {
        public Guid ArmyId { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        public string Icon { get; init; }
        public EFaction? Faction { get; init; }
        public int CountArmies { get; init; }
        public UniverseDto Universe { get; init; }
    }

    public record UniverseDto
    {
        public Guid UniverseId { get; init; }
        public string UniverseName { get; init; }
    }

    public sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Search)
                .MaximumLength(100);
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
            [AsParameters] Request request,
            IDataContext dataContext,
            CancellationToken cancelationToken)
        {
            var query = dataContext.Set<Army>()
                .Include(a => a.Universe)
                .Include(a => a.Miniatures)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();

                query = query.Where(x =>
                    EF.Functions.Like(
                        EF.Functions.Collate(x.Name, "Latin1_General_CI_AI"),
                        $"%{search}%"));
            }

            var armies = await query
                .OrderBy(a => a.Faction)
                .ThenBy(a => a.Name)
                .Select(a => new Result
                {
                    ArmyId = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    Icon = a.Icon,
                    Faction = a.Faction,
                    CountArmies = a.Miniatures.Count(),
                    Universe = new UniverseDto
                    {
                        UniverseId = a.Universe.Id,
                        UniverseName = a.Universe.Name
                    }
                })
                .ToListAsync(cancelationToken);

            return Results.Ok(armies);
        }
    }
}
