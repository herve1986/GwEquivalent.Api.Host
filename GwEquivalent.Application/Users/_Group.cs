using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace GwEquivalent.Application.Users;

public static class _Group
{
    public static RouteGroupBuilder MapGroup(this IEndpointRouteBuilder routeBuilder)
        => routeBuilder
        .MapGroup("/api/User")
        .WithTags("User")
        .WithGroupName("User");
        //.RequireAuthorization();
}
