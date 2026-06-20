using FluentValidation;
using GwEquivalent.Application.Commons.Extensions;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.EquivalantPictures;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace GwEquivalent.Application.EquivalentPictures;

public static class Add
{
    public record Picture
    {
        [FromForm]
        public IFormFile Image { get; init; }
    }

    public sealed class Validator : AbstractValidator<Picture>
    {
        public Validator()
        {
            RuleFor(x => x.Image)
                .NotNull()
                .WithMessage("Image is required.");
        }
    }

    public class Handler : IEndpoint<Picture>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapPost("/{miniatureId}", Handle)
                .DisableAntiforgery()
                .WithName("GwEquivalent: add picture stl for miniature")
                .WithSummary("Add picture STL for miniature")
                .Produces(StatusCodes.Status200OK);
        }

        public static async Task<IResult> Handle(
            [FromForm] Picture picture,
            [FromRoute] Guid miniatureId,
            IDataContext context,
            IWebHostEnvironment env,
            CancellationToken cancellationToken)
        {
            var uploadFolder = Path.Combine(env.WebRootPath, "uploads", "Images");

            var fileName = await FileStorage.SaveImageAsync(
                picture.Image,
                uploadFolder,
                cancellationToken);

            var equivalentPicture = new EquivalentPicture
            {
                ImagePath = Path.Combine("uploads/Images", fileName),
                MiniatureId = miniatureId
            };

            context.Set<EquivalentPicture>().Add(equivalentPicture);
            await context.SaveChangesAsync(cancellationToken);

            return Results.Ok(equivalentPicture);
        }
    }
}
