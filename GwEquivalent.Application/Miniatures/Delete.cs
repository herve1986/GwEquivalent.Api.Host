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

public static class Delete
{
    public record Request
    {
        [FromRoute]
        public Guid miniatureId { get; init; }
    }

    public class Handler : IEndpoint<Request>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapDelete("/{miniatureId}", Handle)
                .WithName("GwEquivalent: delete miniature")
                .WithSummary("Delete a miniature by id");
        }
        public async static Task<IResult> Handle(
            [AsParameters] Request request,
            IDataContext context,
            IWebHostEnvironment env,
            CancellationToken cancellationToken)
        {
            var miniature = await context.Set<Miniature>()
               .Include(m => m.Stls)
               .FirstOrDefaultAsync(m => m.Id == request.miniatureId, cancellationToken);

            if (miniature is null)
            {
                return Results.NotFound($"Aucune miniature trouvée pour l'ID {request.miniatureId}");
            }

            // 1. Supprimer l'image de la miniature
            if (!string.IsNullOrWhiteSpace(miniature.Image))
            {
                var relativePath = miniature.Image
                    .Replace("\\", "/")
                    .TrimStart('/');

                var miniatureImagePath = Path.Combine(env.WebRootPath, relativePath);

                if (File.Exists(miniatureImagePath))
                {
                    File.Delete(miniatureImagePath);
                }
            }

            // 2. Supprime les images stl équivalentes de la minaiture
            foreach (var pic in miniature.Stls)
            {
                if (!string.IsNullOrWhiteSpace(pic.ImagePath))
                {
                    var relativePath = pic.ImagePath
                        .Replace("\\", "/")
                        .TrimStart('/');

                    var equivalentPath = Path.Combine(env.WebRootPath, relativePath);

                    if (File.Exists(equivalentPath))
                    {
                        File.Delete(equivalentPath);
                    }
                }
            }

            context.Set<Stl>().RemoveRange(miniature.Stls);
            context.Set<Miniature>().Remove(miniature);

            await context.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
