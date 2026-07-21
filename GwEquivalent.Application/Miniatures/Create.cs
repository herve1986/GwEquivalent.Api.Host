using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Miniatures;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace GwEquivalent.Application.Miniatures;

public static class Create
{
    public sealed record Request
    {
        [FromForm]
        public string Name { get; init; } = string.Empty;

        [FromForm]
        public string? Description { get; init; }

        [FromForm]
        public IFormFile Image { get; init; } = null!;

        [FromForm]
        public Guid ArmyId { get; init; }
    }

    public sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.ArmyId)
                .NotEmpty();

            RuleFor(x => x.Image)
                .NotNull()
                .Must(image => image.Length > 0)
                .WithMessage("L'image est obligatoire.");

            RuleFor(x => x.Image.Length)
                .LessThanOrEqualTo(5 * 1024 * 1024)
                .When(x => x.Image is not null)
                .WithMessage("L'image ne peut pas dépasser 5 Mo.");
        }
    }

    public sealed class Handler : IEndpoint<Request>
    {
        public IEndpointConventionBuilder MapEndpoint(
            IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapPost("/", Handle)
                .DisableAntiforgery()
                .WithName("GwEquivalent: create miniature")
                .WithSummary("Create a new miniature")
                .Accepts<Request>("multipart/form-data")
                .Produces<Miniature>(StatusCodes.Status201Created)
                .ProducesProblem(StatusCodes.Status400BadRequest);
        }

        public static async Task<IResult> Handle(
            [FromForm] Request request,
            IDataContext dataContext,
            IImageStorageService imageStorage,
            CancellationToken cancellationToken)
        {
            var imageUrl = await imageStorage.SaveImageAsync(
                request.Image,
                $"miniatures/{request.ArmyId}",
                cancellationToken);

            var miniature = new Miniature
            {
                Name = request.Name,
                Description = request.Description,
                Image = imageUrl,
                ArmyId = request.ArmyId
            };

            dataContext.Set<Miniature>().Add(miniature);

            await dataContext.SaveChangesAsync(cancellationToken);

            return Results.Created($"/api/miniatures/{miniature.Id}",miniature);
        }
    }
}