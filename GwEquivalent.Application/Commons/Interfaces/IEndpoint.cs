using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace GwEquivalent.Application.Commons.Interfaces;

public interface IEndpoint
{
    IEndpointConventionBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder);
}

public interface IEndpoint<TRequest> : IEndpoint where TRequest : class;
