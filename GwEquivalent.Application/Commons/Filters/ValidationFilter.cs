using FluentValidation;
using GwEquivalent.Application.Commons.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;


namespace GwEquivalent.Application.Commons.Filters;

public static class ValidationFilter
{
    public static void AddValidationFilter(this IEndpointConventionBuilder builder, Type endpointType)
    {
        var requestType = endpointType
            .GetInterfaces()
            .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEndpoint<>))
            ?.GetGenericArguments()[0];

        if (requestType is null || builder is not RouteHandlerBuilder routeHandlerBuilder)
            return;

        var validatorType = typeof(IValidator<>).MakeGenericType(requestType);

        routeHandlerBuilder.AddEndpointFilter(async (context, next) =>
        {
            var request = context.Arguments.FirstOrDefault(a => requestType.IsInstanceOfType(a));

            if (request is not null
                && context.HttpContext.RequestServices.GetService(validatorType) is IValidator validator)
            {
                var result = await validator.ValidateAsync(
                    new ValidationContext<object>(request),
                    context.HttpContext.RequestAborted);

                if (!result.IsValid)
                {
                    return Results.BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Type = "Validation",
                        Errors = result.Errors.Select(e => new
                        {
                            e.PropertyName,
                            e.ErrorMessage
                        })
                    });
                }
            }

            return await next(context);
        });
    }
}
