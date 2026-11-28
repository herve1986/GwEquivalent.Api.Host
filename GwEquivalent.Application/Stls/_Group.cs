using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;


namespace GwEquivalent.Application.Stls;

public static class _Group
{
    public static RouteGroupBuilder MapGroup(this IEndpointRouteBuilder routeBuilder)
      => routeBuilder
        .MapGroup("/api/Stls")
        .WithTags("Stls")
        .WithGroupName("Stls")
        .RequireAuthorization();
}
