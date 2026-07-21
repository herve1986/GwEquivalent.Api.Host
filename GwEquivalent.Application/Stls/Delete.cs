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

public static class Delete
{
    public record Request
    {
        [FromRoute]
        public Guid StlId { get; init; }
    }

    public sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.StlId)
                .NotEmpty();
        }
    }

    public class Handler : IEndpoint<Request>
    {
        public IEndpointConventionBuilder MapEndpoint(
            IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapDelete("/{StlId}", Handle)
                .WithName("GwEquivalent:DeleteStl")
                .WithSummary("Delete STL and its linked image")
                .Produces(StatusCodes.Status204NoContent)
                .Produces(StatusCodes.Status404NotFound);
        }

        public static async Task<IResult> Handle(
            [AsParameters] Request request,
            IDataContext context,
            IImageStorageService imageStorage,
            CancellationToken cancellationToken)
        {
            var stl = await context.Set<Stl>()
                .SingleOrDefaultAsync(
                    x => x.Id == request.StlId,
                    cancellationToken);

            if (stl is null)
            {
                return Results.NotFound(
                    $"Aucun STL trouvé pour l'ID {request.StlId}");
            }

            var imageUrl = stl.ImagePath;

            context.Set<Stl>().Remove(stl);

            await context.SaveChangesAsync(cancellationToken);

            if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                await imageStorage.DeleteImageAsync(
                    imageUrl,
                    cancellationToken);
            }

            return Results.NoContent();
        }
    }
}