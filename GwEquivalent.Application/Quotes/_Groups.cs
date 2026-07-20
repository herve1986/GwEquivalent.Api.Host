using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace GwEquivalent.Application.Quotes;

public static class _Groups
{
    public static RouteGroupBuilder MapGroup(this IEndpointRouteBuilder routeBuilder)
    => routeBuilder
    .MapGroup("/api/Quotes")
    .WithTags("Quotes")
    .WithGroupName("Quotes");
    //.RequireAuthorization();
}
