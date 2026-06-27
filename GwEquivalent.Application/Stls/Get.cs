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

public static class Get
{
    public record Request
    {
        [FromRoute]
        public Guid MiniatureId { get; init; }
    }
    public record Result
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public string ImagePath { get; set; }
        public string StlUrl { get; set; }
        public string description { get; set; }
    }



    public sealed class validator : AbstractValidator<Request>
    {
        public validator()
        {
            RuleFor(x => x.MiniatureId)
                .NotEmpty();
        }
    }

    public class Handler : IEndpoint<Result>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapGet("/{MiniatureId}", Handle)
                .WithName("GwEquivalent: get all stls for a miniature")
                .WithSummary("Get all stls for a miniature")
                .Produces<IEnumerable<Result>>();
        }
        public async static Task<IResult> Handle(
            [AsParameters] Request request,
            IDataContext dataContext,
            CancellationToken cancelationToken)
        {
            var stl = await dataContext.Set<Stl>()
                .Where(s => s.MiniatureId == request.MiniatureId)
                .OrderBy(s => s.Name)
                .Select(s => new Result
                {
                    Id = s.Id,
                    Name = s.Name,
                    ImagePath = s.ImagePath,
                    StlUrl = s.StlUrl,
                    description = s.Description
                })
                .ToListAsync(cancelationToken);

            return Results.Ok(stl);
        }
    }
}
