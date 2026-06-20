using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace GwEquivalent.Application.EquivalentPictures;

public static class _Group
{
    public static RouteGroupBuilder MapGroup(this IEndpointRouteBuilder routeBuilder)
      => routeBuilder
        .MapGroup("/api/EquivalentPictures")
        .WithTags("EquivalentPictures")
        .WithGroupName("EquivalentPictures");
        //.RequireAuthorization();
}
