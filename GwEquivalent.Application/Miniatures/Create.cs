using FluentValidation;
using GwEquivalent.Application.Commons.Extensions;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Miniatures;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace GwEquivalent.Application.Miniatures;

public static class Create
{
    public record Request
    {
        [FromForm]
        public string Name { get; init; }
        [FromForm]
        public string? Description { get; init; }
        [FromForm]
        public IFormFile Image { get; init; }
        [FromForm]
        public Guid ArmyId { get; init; }
    }

    public sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.ArmyId).NotEmpty();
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
                .WithName("GwEquivalent: create miniature")
                .WithSummary("Create a new miniature")
                .Produces<IEnumerable<Request>>();
        }

        public async static Task<IResult> Handle(
            [FromForm] Request request,
            IDataContext dataContext,
            IWebHostEnvironment env,
            CancellationToken cancellationToken)
        {
            var uploadFolder = Path.Combine(env.WebRootPath, "uploads", "Images");

            var fileName = await FileStorage.SaveImageAsync(
                request.Image,
                uploadFolder,
                cancellationToken);

            var miniature = new Miniature
            {
                Name = request.Name,
                Description = request.Description,
                Image = $"/Uploads/Images/{fileName}",
                ArmyId = request.ArmyId
            };

            dataContext.Set<Miniature>().Add(miniature);

            await dataContext.SaveChangesAsync(cancellationToken);

            return Results.Ok();
        }
    }
}
