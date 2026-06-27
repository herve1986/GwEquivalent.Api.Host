using FluentValidation;
using GwEquivalent.Application.Commons.Extensions;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Stls;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;


namespace GwEquivalent.Application.Stls;

public static class Create
{
    public record Request
    {
        [FromForm]
        public string Name { get; init; }
        [FromForm]
        public IFormFile ImagePath { get; init; }
        [FromForm]
        public string StlUrl { get; init; }
        [FromForm]
        public string? description { get; init; }
        [FromForm]
        public Guid MiniatureId { get; init; }
    }

    public sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.ImagePath)
                .NotNull()
                .WithMessage("Image is required.");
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
                .WithName("GwEquivalent: add picture stl for miniature")
                .WithSummary("Add picture STL for miniature")
                .Produces(StatusCodes.Status200OK);
        }

        public static async Task<IResult> Handle(
            [FromForm] Request request,
            IDataContext context,
            IWebHostEnvironment env,
            CancellationToken cancellationToken)
        {
            var uploadFolder = Path.Combine(env.WebRootPath, "uploads", "Images");

            var fileName = await FileStorage.SaveImageAsync(
                request.ImagePath,
                uploadFolder,
                cancellationToken);

            var stl = new Stl
            {
                Name = request.Name,
                StlUrl = request.StlUrl,
                Description = request.description,
                ImagePath = $"/Uploads/Images/{fileName}",
                MiniatureId = request.MiniatureId
            };

            context.Set<Stl>().Add(stl);
            await context.SaveChangesAsync(cancellationToken);

            return Results.Ok(stl);
        }
    }
}
