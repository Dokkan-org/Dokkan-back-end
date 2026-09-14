using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace Dokkan.Api;

public static class RateLimitingConfig
{
    public static IServiceCollection AddRateLimitingConfig(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddFixedWindowLimiter("AuthPolicy", configureOptions =>
            {
                configureOptions.PermitLimit = 5;
                configureOptions.Window = TimeSpan.FromMinutes(1);
                configureOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                configureOptions.QueueLimit = 0;
            });

            options.AddFixedWindowLimiter("ApiPolicy", configureOptions =>
            {
                configureOptions.PermitLimit = 100;
                configureOptions.Window = TimeSpan.FromMinutes(1);
                configureOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                configureOptions.QueueLimit = 10;
            });

            options.AddFixedWindowLimiter("StrictPolicy", configureOptions =>
            {
                configureOptions.PermitLimit = 10;
                configureOptions.Window = TimeSpan.FromMinutes(1);
                configureOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                configureOptions.QueueLimit = 0;
            });

            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    title = "Too Many Requests",
                    status = 429,
                    detail = "Rate limit exceeded. Please try again later."
                }, cancellationToken);
            };
        });

        return services;
    }
}
