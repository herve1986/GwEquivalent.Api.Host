using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Stls;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Application.Stls;

public static class Update
{
    public record Request
    {
        [FromRoute]
        public Guid StlId { get; init; }

        [FromForm]
        public string? Name { get; init; }

        [FromForm]
        public string? StlUrl { get; init; }

        [FromForm]
        public string? Description { get; init; }

        [FromForm]
        public IFormFile? Image { get; init; }
    }

    public sealed class Validator : AbstractValidator<Request>
    {
        private static readonly string[] AllowedContentTypes =
        [
            "image/jpeg",
            "image/png",
            "image/webp"
        ];

        public Validator()
        {
            RuleFor(x => x.StlId)
                .NotEmpty();

            RuleFor(x => x.Name)
                .MaximumLength(255)
                .When(x => !string.IsNullOrWhiteSpace(x.Name));

            RuleFor(x => x.StlUrl)
                .MaximumLength(2048)
                .When(x => !string.IsNullOrWhiteSpace(x.StlUrl));

            RuleFor(x => x.Description)
                .MaximumLength(4000)
                .When(x => x.Description is not null);

            RuleFor(x => x.Image)
                .Must(image => image is null || image.Length > 0)
                .WithMessage("L'image est vide.");

            RuleFor(x => x.Image)
                .Must(image =>
                    image is null ||
                    image.Length <= 5 * 1024 * 1024)
                .WithMessage("L'image ne peut pas dépasser 5 Mo.");

            RuleFor(x => x.Image)
                .Must(image =>
                    image is null ||
                    AllowedContentTypes.Contains(image.ContentType))
                .WithMessage(
                    "Seuls les formats JPG, PNG et WebP sont autorisés.");
        }
    }

    public class Handler : IEndpoint<Request>
    {
        public IEndpointConventionBuilder MapEndpoint(
            IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapPut("/{StlId}", Handle)
                .DisableAntiforgery()
                .WithName("GwEquivalent: update stl")
                .WithSummary("Update a stl by id")
                .Accepts<Request>("multipart/form-data")
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound);
        }

        public static async Task<IResult> Handle(
            [FromForm] Request request,
            IDataContext dataContext,
            IImageStorageService imageStorage,
            CancellationToken cancellationToken)
        {
            var stl = await dataContext.Set<Stl>()
                .FirstOrDefaultAsync(
                    x => x.Id == request.StlId,
                    cancellationToken);

            if (stl is null)
            {
                return Results.NotFound(
                    $"Aucun STL trouvé pour l'ID {request.StlId}");
            }

            string? oldImageUrl = null;
            string? newImageUrl = null;

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                stl.Name = request.Name.Trim();
            }

            if (!string.IsNullOrWhiteSpace(request.StlUrl))
            {
                stl.StlUrl = request.StlUrl.Trim();
            }

            if (request.Description is not null)
            {
                stl.Description =
                    string.IsNullOrWhiteSpace(request.Description)
                        ? null
                        : request.Description.Trim();
            }

            if (request.Image is not null)
            {
                oldImageUrl = stl.ImagePath;

                newImageUrl = await imageStorage.SaveImageAsync(
                    request.Image,
                    $"stls/{stl.MiniatureId}",
                    cancellationToken);

                stl.ImagePath = newImageUrl;
            }

            try
            {
                await dataContext.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(newImageUrl))
                {
                    await imageStorage.DeleteImageAsync(
                        newImageUrl,
                        cancellationToken);
                }

                throw;
            }

            if (!string.IsNullOrWhiteSpace(oldImageUrl))
            {
                await imageStorage.DeleteImageAsync(
                    oldImageUrl,
                    cancellationToken);
            }

            return Results.Ok(new
            {
                id = stl.Id,
                name = stl.Name,
                stlUrl = stl.StlUrl,
                description = stl.Description,
                imagePath = stl.ImagePath
            });
        }
    }
}