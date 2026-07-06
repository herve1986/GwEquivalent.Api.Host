using FluentValidation;
using GwEquivalent.Application.Commons.Extensions;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Armies;
using GwEquivalent.Domain.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace GwEquivalent.Application.Armies;

public static class Create
{
    public record Request
    {
        [FromForm]
        public string Name { get; init; }
        [FromForm]
        public string Description { get; init; }
        [FromForm]
        public IFormFile? Icon { get; init; }
        [FromForm]
        public EFaction Faction { get; init; }
        [FromForm]
        public Guid UniverseID { get; init; }
    }

    public sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Name).NotEmpty();
        }
    }


    public class Handler : IEndpoint<Request>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapPost("/", Handle)
                .DisableAntiforgery()
                .WithName("GwEquivalent: create army")
                .WithSummary("Create a new army")
                .Produces<IEnumerable<Request>>();
        }

        public async static Task<IResult> Handle(
            [FromForm] Request request,
            IDataContext context,
            IWebHostEnvironment env,
            CancellationToken cancellationToken)
        {
            string? iconPath = null;

            if (request.Icon is not null && request.Icon.Length > 0)
            {
                var uploadFolder = Path.Combine(env.WebRootPath, "uploads", "IconArmy");

                var fileName = await FileStorage.SaveImageAsync(
                    request.Icon,
                    uploadFolder,
                    cancellationToken);

                iconPath = $"/uploads/IconArmy/{fileName}";
            }

            var army = new Army
            {
                Name = request.Name,
                Description = request.Description,
                Icon = iconPath,
                Faction = request.Faction,
                UniverseId = request.UniverseID
            };

            await context.Set<Army>().AddAsync(army,cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return Results.Ok(army);
        }
    }
}
