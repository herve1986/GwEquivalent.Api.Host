using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Stls;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace GwEquivalent.Application.Stls;

public static class Create
{
    public record Request
    {
        [FromForm]
        public string Name { get; init; } = string.Empty;

        [FromForm]
        public IFormFile ImagePath { get; init; } = null!;

        [FromForm]
        public string StlUrl { get; init; } = string.Empty;

        [FromForm]
        public string? Description { get; init; }

        [FromForm]
        public Guid MiniatureId { get; init; }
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
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.StlUrl)
                .NotEmpty()
                .MaximumLength(2000);

            RuleFor(x => x.MiniatureId)
                .NotEmpty();

            RuleFor(x => x.Description)
                .MaximumLength(4000)
                .When(x => !string.IsNullOrWhiteSpace(x.Description));

            RuleFor(x => x.ImagePath)
                .NotNull()
                .WithMessage("L'image est obligatoire.");

            RuleFor(x => x.ImagePath)
                .Must(image => image is not null && image.Length > 0)
                .WithMessage("L'image est vide.");

            RuleFor(x => x.ImagePath)
                .Must(image =>
                    image is null ||
                    image.Length <= 5 * 1024 * 1024)
                .WithMessage("L'image ne peut pas dépasser 5 Mo.");

            RuleFor(x => x.ImagePath)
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
                .MapPost("/", Handle)
                .DisableAntiforgery()
                .WithName("GwEquivalent: add picture stl for miniature")
                .WithSummary("Add picture STL for miniature")
                .Accepts<Request>("multipart/form-data")
                .Produces<Stl>(StatusCodes.Status201Created)
                .ProducesProblem(StatusCodes.Status400BadRequest);
        }

        public static async Task<IResult> Handle(
            [FromForm] Request request,
            IDataContext context,
            IImageStorageService imageStorage,
            CancellationToken cancellationToken)
        {
            var imageUrl = await imageStorage.SaveImageAsync(
                request.ImagePath,
                $"stls/{request.MiniatureId}",
                cancellationToken);

            var stl = new Stl
            {
                Name = request.Name.Trim(),
                StlUrl = request.StlUrl.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),
                ImagePath = imageUrl,
                MiniatureId = request.MiniatureId
            };

            context.Set<Stl>().Add(stl);

            try
            {
                await context.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                await imageStorage.DeleteImageAsync(
                    imageUrl,
                    cancellationToken);

                throw;
            }

            return Results.Created(
                $"/api/stls/{stl.Id}",
                stl);
        }
    }
}