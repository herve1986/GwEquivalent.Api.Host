using FluentValidation;
using GwEquivalent.Application.Commons.Extensions;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Miniatures;
using GwEquivalent.Domain.Entities.Stls;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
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
        public Guid MiniatureId {  get; init; }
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

    public sealed class validator : AbstractValidator<DataRequest>
    {
        public validator()
        {
            RuleFor(x => x.Name)
                .MaximumLength(100);
            RuleFor(x => x.Description)
                .MaximumLength(4000)
                .When(x => !string.IsNullOrWhiteSpace(x.Description));
        }
    }

    public class Handler : IEndpoint<Request>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapPut("/{MiniatureId}", Handle)
                .DisableAntiforgery()
                .WithName("GwEquivalent: update miniature")
                .WithSummary("Update a miniature by id")
                .Produces<Request>();
        }

        public async static Task<IResult> Handle(
            [AsParameters] Request request,
            [FromForm] DataRequest dataRequest,
            IDataContext dataContext,
            IWebHostEnvironment env,
            CancellationToken cancellationToken)
        {
            var miniature = await dataContext.Set<Miniature>()
                .FirstOrDefaultAsync(m => m.Id == request.MiniatureId, cancellationToken);

            if (miniature is null)
            {
                return Results.NotFound($"Aucune fig trouvée pour l'ID {request.MiniatureId}");
            }

            string? oldImagePathToDelete = null;

            if (dataRequest.Image is not null)
            {
                var uploadFolder = Path.Combine(
                    env.WebRootPath,
                    "uploads",
                    "Images");

                oldImagePathToDelete = miniature.Image;

                var fileName = await FileStorage.SaveImageAsync(
                    dataRequest.Image,
                    uploadFolder,
                    cancellationToken);

                miniature.Image = $"/Uploads/Images/{fileName}";
            }

            if (!string.IsNullOrWhiteSpace(dataRequest.Name))
            {
                miniature.Name = dataRequest.Name;
            }

            if (!string.IsNullOrWhiteSpace(dataRequest.Description))
            {
                miniature.Description = dataRequest.Description;
            }

            if (dataRequest.ArmyId.HasValue)
            {
                miniature.ArmyId = dataRequest.ArmyId.Value;
            }

            await dataContext.SaveChangesAsync(cancellationToken);

            if (!string.IsNullOrWhiteSpace(oldImagePathToDelete))
            {
                var oldFilePath = Path.Combine(
                    env.WebRootPath,
                    "uploads",
                    "Images",
                    Path.GetFileName(oldImagePathToDelete));

                if (File.Exists(oldFilePath))
                {
                    File.Delete(oldFilePath);
                }
            }

            return Results.Ok();
        }
    }
}
