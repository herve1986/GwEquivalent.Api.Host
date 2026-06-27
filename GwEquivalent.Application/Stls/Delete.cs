using FluentValidation;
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
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapDelete("/{StlId}", Handle)
                .WithName("GwEquivalent:DeleteStl")
                .WithSummary("Delete STL and its linked image")
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound);
        }

        public static async Task<IResult> Handle(
            [AsParameters] Request request,
            IDataContext context,
            IWebHostEnvironment env,
            CancellationToken cancellationToken)
        {
            var stl = await context.Set<Stl>()
                .SingleOrDefaultAsync(x => x.Id == request.StlId, cancellationToken);

            if (stl is null)
            {
                return Results.NotFound();
            }

            if (!string.IsNullOrWhiteSpace(stl.ImagePath))
            {
                var relativePath = stl.ImagePath
                    .Replace("\\", "/")
                    .TrimStart('/');

                var physicalPath = Path.Combine(
                    env.WebRootPath,
                    relativePath
                );

                Console.WriteLine($"ImagePath DB : {stl.ImagePath}");
                Console.WriteLine($"WebRootPath : {env.WebRootPath}");
                Console.WriteLine($"PhysicalPath : {physicalPath}");
                Console.WriteLine($"File exists : {File.Exists(physicalPath)}");

                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                }
            }

            context.Set<Stl>().Remove(stl);

            await context.SaveChangesAsync(cancellationToken);

            return Results.Ok();
        }
    }
}