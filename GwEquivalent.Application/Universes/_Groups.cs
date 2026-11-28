using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;


namespace GwEquivalent.Application.Universes
{
    public static class _Group
    {
        public static RouteGroupBuilder MapGroup(this IEndpointRouteBuilder routeBuilder)
           => routeBuilder
            .MapGroup("/api/Universes")
            .WithTags("Universes")
            .WithGroupName("Universes")
            .RequireAuthorization();
    }
}
