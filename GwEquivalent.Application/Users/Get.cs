using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Users;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Application.Users;

public static class Get
{
    public record Result
    {
        public Guid Id { get; init; }
        public string FirstName { get; init; }
        public string LastName { get; init; }
        public string Username { get; init; }
        public string Avatar { get; init; }
    }

    public sealed class validator : AbstractValidator<Result>
    {
        public validator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty();

            RuleFor(x => x.LastName)
                .NotEmpty();
        }
    }

    public class Handler : IEndpoint<Result>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapGet("/", Handle)
                .WithName("GwEquivalent: get all users")
                .WithSummary("Get all users")
                .Produces<IEnumerable<Result>>();
        }
        public async static Task<IResult> Handle(
            IDataContext dataContext,
            CancellationToken cancelationToken)
        {
            var users = await dataContext.Set<User>()
                .OrderBy(m => m.FirstName)
                .Select(m => new Result
                {
                    Id = m.Id,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    Username = m.Username,
                    Avatar = m.Avatar
                })
                .ToListAsync(cancelationToken);

            return Results.Ok(users);
        }
    }
}
