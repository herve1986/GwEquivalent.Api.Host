using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Miniatures;
using GwEquivalent.Domain.Entities.Stls;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Application.Miniatures;

public static class Delete
{
    public record Request
    {
        [FromRoute]
        public Guid MiniatureId { get; init; }
    }

    public class Handler : IEndpoint<Request>
    {
        public IEndpointConventionBuilder MapEndpoint(
            IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapDelete("/{miniatureId}", Handle)
                .WithName("GwEquivalent: delete miniature")
                .WithSummary("Delete a miniature by id");
        }

        public static async Task<IResult> Handle(
            [AsParameters] Request request,
            IDataContext context,
            IImageStorageService imageStorage,
            CancellationToken cancellationToken)
        {
            var miniature = await context.Set<Miniature>()
                .Include(m => m.Stls)
                .FirstOrDefaultAsync(
                    m => m.Id == request.MiniatureId,
                    cancellationToken);

            if (miniature is null)
            {
                return Results.NotFound(
                    $"Aucune miniature trouvée pour l'ID {request.MiniatureId}");
            }

            if (!string.IsNullOrWhiteSpace(miniature.Image))
            {
                await imageStorage.DeleteImageAsync(
                    miniature.Image,
                    cancellationToken);
            }

            foreach (var stl in miniature.Stls)
            {
                if (!string.IsNullOrWhiteSpace(stl.ImagePath))
                {
                    await imageStorage.DeleteImageAsync(
                        stl.ImagePath,
                        cancellationToken);
                }
            }

            context.Set<Stl>().RemoveRange(miniature.Stls);
            context.Set<Miniature>().Remove(miniature);

            await context.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}