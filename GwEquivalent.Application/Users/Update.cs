using FluentValidation;
using GwEquivalent.Application.Commons.Extensions;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Users;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;


namespace GwEquivalent.Application.Users;

internal class Update
{
    public record Request
    {
        [FromRoute]
        public Guid UserId { get; init; }
    }

    public record DataRequest
    {
        [FromForm]
        public string? Username { get; init; }
        [FromForm]
        public IFormFile? Avatar { get; init; }
    }

    public sealed class validator : AbstractValidator<DataRequest>
    {
        public validator()
        {
            RuleFor(x => x.Username)
                .MaximumLength(50);
        }
    }

    public class Handler : IEndpoint<Request>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapPut("/{UserId}", Handle)
                .DisableAntiforgery()
                .WithName("GwEquivalent: update user")
                .WithSummary("Update a user by id")
                .Produces<Request>();
        }

        public async static Task<IResult> Handle(
            [AsParameters] Request request,
            [FromForm] DataRequest dataRequest,
            IDataContext dataContext,
            IWebHostEnvironment env,
            CancellationToken cancellationToken)
        {
            var user = await dataContext.Set<User>()
                .FirstOrDefaultAsync(m => m.Id == request.UserId, cancellationToken);

            if (user is null)
            {
                return Results.NotFound($"Aucune fig trouvée pour l'ID {request.UserId}");
            }

            string? oldImagePathToDelete = null;

            if (dataRequest.Avatar is not null)
            {
                var uploadFolder = Path.Combine(
                    env.WebRootPath,
                    "uploads",
                    "Avatars");

                oldImagePathToDelete = user.Avatar;

                var fileName = await FileStorage.SaveImageAsync(
                    dataRequest.Avatar,
                    uploadFolder,
                    cancellationToken);

                user.Avatar = $"/Uploads/Avatars/{fileName}";
            }

            if (!string.IsNullOrWhiteSpace(dataRequest.Username))
            {
                user.Username = dataRequest.Username;
            }

            await dataContext.SaveChangesAsync(cancellationToken);

            if (!string.IsNullOrWhiteSpace(oldImagePathToDelete))
            {
                var oldFilePath = Path.Combine(
                    env.WebRootPath,
                    "uploads",
                    "Avatars",
                    Path.GetFileName(oldImagePathToDelete));

                if (File.Exists(oldFilePath))
                {
                    File.Delete(oldFilePath);
                }
            }

            return Results.Ok(new
            {
                UserId = user.Id,
                UserName = user.Username,
                Avatar = user.Avatar
            });
        }
    }
}
