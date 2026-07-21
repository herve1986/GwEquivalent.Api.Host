using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Miniatures;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Application.Miniatures;

public static class Update
{
    public record Request
    {
        [FromRoute]
        public Guid MiniatureId { get; init; }
    }

    public record DataRequest
    {
        [FromForm]
        public string? Name { get; init; }

        [FromForm]
        public IFormFile? Image { get; init; }

        [FromForm]
        public string? Description { get; init; }

        [FromForm]
        public Guid? ArmyId { get; init; }
    }

    public sealed class Validator : AbstractValidator<DataRequest>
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
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(4000)
                .When(x => !string.IsNullOrWhiteSpace(x.Description));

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
                .MapPut("/{MiniatureId}", Handle)
                .DisableAntiforgery()
                .WithName("GwEquivalent: update miniature")
                .WithSummary("Update a miniature by id")
                .Accepts<DataRequest>("multipart/form-data")
                .Produces(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status404NotFound);
        }

        public static async Task<IResult> Handle(
            [AsParameters] Request request,
            [FromForm] DataRequest dataRequest,
            IDataContext dataContext,
            IImageStorageService imageStorage,
            CancellationToken cancellationToken)
        {
            var miniature = await dataContext.Set<Miniature>()
                .FirstOrDefaultAsync(
                    m => m.Id == request.MiniatureId,
                    cancellationToken);

            if (miniature is null)
            {
                return Results.NotFound(
                    $"Aucune fig trouvée pour l'ID {request.MiniatureId}");
            }

            string? oldImageUrl = null;
            string? newImageUrl = null;

            if (dataRequest.Image is not null)
            {
                oldImageUrl = miniature.Image;

                newImageUrl = await imageStorage.SaveImageAsync(
                    dataRequest.Image,
                    $"miniatures/{miniature.ArmyId}",
                    cancellationToken);

                miniature.Image = newImageUrl;
            }

            if (!string.IsNullOrWhiteSpace(dataRequest.Name))
            {
                miniature.Name = dataRequest.Name.Trim();
            }

            if (dataRequest.Description is not null)
            {
                miniature.Description =
                    string.IsNullOrWhiteSpace(dataRequest.Description)
                        ? null
                        : dataRequest.Description.Trim();
            }

            if (dataRequest.ArmyId.HasValue)
            {
                miniature.ArmyId = dataRequest.ArmyId.Value;
            }

            try
            {
                await dataContext.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                // Si la DB échoue après l'upload,
                // on supprime la nouvelle image devenue orpheline.
                if (!string.IsNullOrWhiteSpace(newImageUrl))
                {
                    await imageStorage.DeleteImageAsync(
                        newImageUrl,
                        cancellationToken);
                }

                throw;
            }

            // On supprime l'ancienne image seulement après
            // que la nouvelle URL a bien été enregistrée en DB.
            if (!string.IsNullOrWhiteSpace(oldImageUrl))
            {
                await imageStorage.DeleteImageAsync(
                    oldImageUrl,
                    cancellationToken);
            }

            return Results.Ok();
        }
    }
}