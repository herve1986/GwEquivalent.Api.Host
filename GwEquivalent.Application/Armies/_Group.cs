using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;


namespace GwEquivalent.Application.Armies
{
    public static class _Group
    {
        public static RouteGroupBuilder MapGroup(this IEndpointRouteBuilder routeBuilder)
           => routeBuilder.MapGroup("/api/Armies")
              .WithTags("Armies")
              .WithGroupName("Armies");
              //.RequireAuthorization();
    }
}
