using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Domain.Entities.Quotes;
using GwEquivalent.Domain.Entities.Stls;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace GwEquivalent.Application.Quotes;

public static class Get
{
    public record Request
    {
        [FromRoute]
        public Guid UniverseId { get; init; }
    }

    public record Result
    {
        public Guid QuoteId { get; init; }
        public string Text { get; init; }
        public string Author { get; init; }
        public Guid UniverseId { get; init; }
    }

    public sealed class validator : AbstractValidator<Request>
    {
        public validator()
        {
            RuleFor(x => x.UniverseId)
                .NotEmpty();
        }
    }

    public class Handler : IEndpoint<Result>
    {
        public IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            return routeBuilder
                .MapGroup()
                .MapGet("/{UniverseId}", Handle)
                .WithName("GwEquivalent: get one quote for universe")
                .WithSummary("Get one quote for universe")
                .Produces<Result>();
        }
        public async static Task<IResult> Handle(
            [AsParameters] Request request,
            IDataContext dataContext,
            CancellationToken cancelationToken)
        {
            var quotes = await dataContext.Set<Quote>()
                .Where(q => q.UniverseId == request.UniverseId)
                .Select(q => new Result
                {
                    Text = q.Text,
                    Author = q.Author,
                    UniverseId = q.UniverseId
                })
                .ToListAsync(cancelationToken);

            if (!quotes.Any())
            {
                return Results.NotFound("Aucune citation trouvée pour cet univers.");
            }

            var random = new Random();

            var quoteRandom = quotes[random.Next(quotes.Count())];

            return Results.Ok(quoteRandom);
        }
    }
}
