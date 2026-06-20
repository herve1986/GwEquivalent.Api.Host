

using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.EquivalantPictures;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using static GwEquivalent.Application.EquivalentPictures.Add;

namespace GwEquivalent.Application.EquivalentPictures;

public class Deletecs
{
    public record Request
    {
        [FromRoute]
        public Guid EquivalentPictureId { get; init; }

    }

    public sealed class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.EquivalentPictureId)
                .NotNull();
        }
    }

    public class Handler : IEndpoint<Picture>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapDelete("/{EquivalentPictureId}", Handle)
                .WithName("GwEquivalent: delete picture stl for miniature")
                .WithSummary("Delete picture STL for miniature")
                .Produces(StatusCodes.Status200OK);
        }

        public static async Task<IResult> Handle(
            [FromRoute] Guid EquivalentPictureId,
            IDataContext context,
            IWebHostEnvironment env,
            CancellationToken cancellationToken)
        {
            var equivalentPicture = await context.Set<EquivalentPicture>()
                .SingleOrDefaultAsync(x => x.Id == EquivalentPictureId);

            if (equivalentPicture is null)
            {
                return Results.NotFound();
            }

            var physicalPath = Path.Combine(
            env.WebRootPath,
            equivalentPicture.ImagePath);

            if (File.Exists(physicalPath))
            {
                File.Delete(physicalPath);
            }

            context.Set<EquivalentPicture>().Remove(equivalentPicture);

            await context.SaveChangesAsync(cancellationToken);

            return Results.Ok();
        }
    }
}
