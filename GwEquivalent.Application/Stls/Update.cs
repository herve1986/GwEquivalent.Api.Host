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
                .When(x => !string.IsNullOrWhiteSpace(x.Description));
        }
    }

    public class Handler : IEndpoint<Request>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapPut("/{StlId}", Handle)
                .DisableAntiforgery()
                .WithName("GwEquivalent: update stl")
                .WithSummary("Update a stl by id")
                .Produces<Request>();
        }

        public async static Task<IResult> Handle(
            [FromForm] Request request,
            [FromRoute] Guid StlId,
            IDataContext dataContext,
            IWebHostEnvironment env,
            CancellationToken cancellationToken)
        {
            var stl = await dataContext.Set<Stl>()
                .FirstOrDefaultAsync(x => x.Id == StlId, cancellationToken);

            if (stl is null)
            {
                return Results.NotFound();
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                stl.Name = request.Name;
            }

            if (!string.IsNullOrWhiteSpace(request.StlUrl))
            {
                stl.StlUrl = request.StlUrl;
            }

            if (!string.IsNullOrWhiteSpace(request.Description))
            {
                stl.Description = request.Description;
            }

            string? oldImagePathToDelete = null;

            if (request.Image is not null)
            {
                var uploadFolder = Path.Combine(
                    env.WebRootPath,
                    "uploads",
                    "Images");

                oldImagePathToDelete = stl.ImagePath;

                var fileName = await FileStorage.SaveImageAsync(
                    request.Image,
                    uploadFolder,
                    cancellationToken);

                stl.ImagePath = $"/Uploads/Images/{fileName}";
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