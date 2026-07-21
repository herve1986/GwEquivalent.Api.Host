using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Users;
using Microsoft.AspNetCore.Builder;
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
            RuleFor(x => x.Username)
                .MaximumLength(50)
                .When(x => x.Username is not null);

            RuleFor(x => x.Avatar)
                .Must(avatar => avatar is null || avatar.Length > 0)
                .WithMessage("L'avatar est vide.");

            RuleFor(x => x.Avatar)
                .Must(avatar =>
                    avatar is null ||
                    avatar.Length <= 5 * 1024 * 1024)
                .WithMessage("L'avatar ne peut pas dépasser 5 Mo.");

            RuleFor(x => x.Avatar)
                .Must(avatar =>
                    avatar is null ||
                    AllowedContentTypes.Contains(avatar.ContentType))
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
                .MapPut("/{UserId}", Handle)
                .DisableAntiforgery()
                .WithName("GwEquivalent: update user")
                .WithSummary("Update a user by id")
                .Accepts<DataRequest>("multipart/form-data")
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status409Conflict);
        }

        public static async Task<IResult> Handle(
            [AsParameters] Request request,
            [FromForm] DataRequest dataRequest,
            IDataContext dataContext,
            IImageStorageService imageStorage,
            CancellationToken cancellationToken)
        {
            var user = await dataContext.Set<User>()
                .FirstOrDefaultAsync(
                    x => x.Id == request.UserId,
                    cancellationToken);

            if (user is null)
            {
                return Results.NotFound(
                    $"Aucun utilisateur trouvé pour l'ID {request.UserId}");
            }

            string? oldAvatarUrl = null;
            string? newAvatarUrl = null;

            if (!string.IsNullOrWhiteSpace(dataRequest.Username))
            {
                var username = dataRequest.Username.Trim();

                var usernameAlreadyExists = await dataContext.Set<User>()
                    .AnyAsync(
                        x => x.Id != request.UserId &&
                             x.Username == username,
                        cancellationToken);

                if (usernameAlreadyExists)
                {
                    return Results.Conflict(new
                    {
                        message = "Ce nom d'utilisateur est déjà utilisé."
                    });
                }

                user.Username = username;
            }

            if (dataRequest.Avatar is not null)
            {
                oldAvatarUrl = user.Avatar;

                newAvatarUrl = await imageStorage.SaveImageAsync(
                    dataRequest.Avatar,
                    $"users/{user.Id}/avatars",
                    cancellationToken);

                user.Avatar = newAvatarUrl;
            }

            try
            {
                await dataContext.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(newAvatarUrl))
                {
                    await imageStorage.DeleteImageAsync(
                        newAvatarUrl,
                        cancellationToken);
                }

                throw;
            }

            if (!string.IsNullOrWhiteSpace(oldAvatarUrl))
            {
                await imageStorage.DeleteImageAsync(
                    oldAvatarUrl,
                    cancellationToken);
            }

            return Results.Ok(new
            {
                userId = user.Id,
                username = user.Username,
                avatar = user.Avatar
            });
        }
    }
}