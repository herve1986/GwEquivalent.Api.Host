using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;


namespace GwEquivalent.Application.Miniatures;

public static class _Group
{
    public static RouteGroupBuilder MapGroup(this IEndpointRouteBuilder routeBuilder)
       => routeBuilder
        .MapGroup("/api/Miniatures")
        .WithTags("Miniature")
        .WithGroupName("Miniature");
        //.RequireAuthorization();
}
