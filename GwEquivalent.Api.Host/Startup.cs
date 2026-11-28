using GwEquivalent.Application;
using GwEquivalent.Application.Armies;
using GwEquivalent.Application.Commons.Filters;
using GwEquivalent.Application.Commons.Interfaces;
using GwEquivalent.Application.Commons.Services;
using GwEquivalent.Domain.Commons;
using GwEquivalent.Infrastructure.Persistences;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.OpenApi;
using System.Diagnostics;
using System.Reflection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace GwEquivalent.Api.Host;

public static class StartUp
{
    public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration configuration,
       IWebHostEnvironment environment)
    {
        services.AddControllers();
        services.AddDbContext<IDataContext, Context>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString(/*"LocalWindowsConnection"*/ "DefaultConnection"))
                .EnableSensitiveDataLogging(true);
        });

        services.AddEndpointsApiExplorer();
        services.RegisterEndpointsFromAssemblyContaining<Get.Handler>();

        services.AddSwaggerGen(x =>
        {
            //https://localhost:7292/swagger

            x.CustomSchemaIds(type => type.ToString().Replace("+", "."));
            x.SwaggerDoc("v1", new OpenApiInfo
            {
                Title =
                    $"GwEquivalent API ({environment.EnvironmentName} {Assembly.GetExecutingAssembly().GetName().Version?.ToString(3)})",
                Version = "v1"
            });

            x.TagActionsBy(api => [api.GroupName ?? api.ActionDescriptor.RouteValues["controller"]]);
            x.DocInclusionPredicate((_, __) => true);

            x.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("oauth2", document)] = []
            });

            const string pathXmlDoc = "GwEquivalent.v1.Api";
            if (File.Exists(pathXmlDoc)) x.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, pathXmlDoc));
        });
        services.AddApplication();
        services.AddSingleton(provider =>
        {
            var url = configuration["Supabase:Url"]
                ?? throw new InvalidOperationException(
                    "Supabase:Url n'est pas configuré.");

            var serviceRoleKey =
                configuration["Supabase:ServiceRoleKey"]
                ?? throw new InvalidOperationException(
                    "Supabase:ServiceRoleKey n'est pas configuré.");

            var options = new Supabase.SupabaseOptions
            {
                AutoConnectRealtime = false,
                AutoRefreshToken = false
            };

            return new Supabase.Client(url, serviceRoleKey, options);
        });
        services.AddScoped<IImageStorageService, SupabaseImageStorageService>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
           .AddJwtBearer(options =>
           {
               options.TokenValidationParameters = new TokenValidationParameters
               {
                   ValidateIssuerSigningKey = true,
                   IssuerSigningKey = new SymmetricSecurityKey(
                       Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)),
                   ValidateIssuer = false,
                   ValidateAudience = false,
                   ValidateLifetime = true,
                   ClockSkew = TimeSpan.Zero
               };
           });

        services.AddAuthorization();

        return services;
    }

    public static WebApplication MapEndpoints(this WebApplication app)
    {
        var endpoints = app.Services.GetRequiredService<IEnumerable<IEndpoint>>();
        foreach (var endpoint in endpoints)
        {
            endpoint.MapEndpoint(app)
                .AddValidationFilter(endpoint.GetType());
        }

        return app;
    }

    public static IServiceCollection RegisterEndpointsFromAssemblyContaining<T>(this IServiceCollection services)
    {
        var assembly = typeof(T).Assembly;

        var endpointTypes = assembly.GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IEndpoint)) &&
                        t is { IsClass: true, IsAbstract: false, IsInterface: false });

        var serviceDescriptors = endpointTypes
            .Select(type => ServiceDescriptor.Transient(typeof(IEndpoint), type))
            .ToArray();

        services.TryAddEnumerable(serviceDescriptors);
        return services;
    }


    [Conditional("RESETDB")]
    public static void ResetDatabase(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        try
        {
            var dbContext = services.GetRequiredService<Context>();

            DbInitializer.Initialize(dbContext);
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();

            logger.LogError(ex, "An error occurred while seeding the database.");
        }
    }

}
