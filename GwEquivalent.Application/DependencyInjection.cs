using GwEquivalent.Application.Commons.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace GwEquivalent.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<FileStorage>();
        return services;
    }
}
