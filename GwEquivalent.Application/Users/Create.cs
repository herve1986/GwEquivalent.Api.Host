using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Users;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Application.Users;

public class Create
{
    public record Request
    {
        [FromForm]
        public string FirstName { get; init; } = string.Empty;

        [FromForm]
        public string LastName { get; init; } = string.Empty;

        [FromForm]
        public string Username { get; init; } = string.Empty;

        [FromForm]
        public string Password { get; init; } = string.Empty;

        [FromForm]
        public IFormFile Avatar { get; init; } = null!;
    }

    public sealed class Validator : AbstractValidator<Request>
    {
        private static readonly string[] AllowedContentTypes =
        [
            "image/jpeg",
            "image/png",
            "image/webp"
        ];

        public Validator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.LastName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Username)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8)
                .MaximumLength(100);

            RuleFor(x => x.Avatar)
                .NotNull()
                .WithMessage("L'avatar est obligatoire.");

            RuleFor(x => x.Avatar)
                .Must(avatar => avatar is not null && avatar.Length > 0)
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
                .MapPost("/", Handle)
                .DisableAntiforgery()
                .WithName("GwEquivalent: create a user")
                .WithSummary("Create a user")
                .Accepts<Request>("multipart/form-data")
                .Produces(StatusCodes.Status201Created)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status409Conflict);
        }

        public static async Task<IResult> Handle(
            [FromForm] Request request,
            IDataContext context,
            IImageStorageService imageStorage,
            CancellationToken cancellationToken)
        {
            var username = request.Username.Trim();

            var usernameAlreadyExists = await context.Set<User>()
                .AnyAsync(
                    user => user.Username == username,
                    cancellationToken);

            if (usernameAlreadyExists)
            {
                return Results.Conflict(new
                {
                    message = "Ce nom d'utilisateur est déjà utilisé."
                });
            }

            var avatarUrl = await imageStorage.SaveImageAsync(
                request.Avatar,
                "users/avatars",
                cancellationToken);

            var user = new User
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Username = username,
                Avatar = avatarUrl
            };

            var hasher = new PasswordHasher<User>();

            user.PasswordHash = hasher.HashPassword(
                user,
                request.Password);

            context.Set<User>().Add(user);

            try
            {
                await context.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                await imageStorage.DeleteImageAsync(
                    avatarUrl,
                    cancellationToken);

                throw;
            }

            return Results.Created(
                $"/api/users/{user.Id}",
                new
                {
                    id = user.Id,
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    username = user.Username,
                    avatar = user.Avatar
                });
        }
    }
}