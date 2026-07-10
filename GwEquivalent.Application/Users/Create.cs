using FluentValidation;
using GwEquivalent.Application.Commons.Extensions;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Users;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;

namespace GwEquivalent.Application.Users;

public class Create
{
    public record Request
    {
        public string FirstName { get; init; }
        public string LastName { get; init; }
        public string Username { get; init; }
        public string Password { get; init; }
        public IFormFile Avatar { get; init; }
    }

    public sealed class Validator : AbstractValidator<Request>
    {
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
                .MaximumLength(100);
        }
    }


    public class Handler : IEndpoint<Request>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapPost("/", Handle)
                .WithName("GwEquivalent: create a user")
                .WithSummary("Create a user")
                .Produces<Request>();
        }

        public async static Task<IResult> Handle(
            Request request,
            IDataContext context,
            IWebHostEnvironment env,
            CancellationToken cancellationToken)
        {
            var uploadFolder = Path.Combine(env.WebRootPath, "uploads", "Avatars");

            var fileName = await FileStorage.SaveImageAsync(
                request.Avatar,
                uploadFolder,
                cancellationToken);

            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Username = request.Username,
                Avatar = $"/Uploads/Avatars/{fileName}",
            };

            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, request.Password);
            context.Set<User>().Add(user);

            await context.SaveChangesAsync(cancellationToken);

            return Results.Ok(user);
        }
    }
}
