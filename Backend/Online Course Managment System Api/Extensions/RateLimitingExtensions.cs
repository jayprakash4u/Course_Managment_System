using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;

namespace Online_Course_Managment_System_Api.Extensions;

public static class RateLimitingExtensions
{
    public static IServiceCollection AddCustomRateLimiting(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var globalSection = configuration.GetSection("RateLimiting:Global");
        var authSection = configuration.GetSection("RateLimiting:Auth");

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.OnRejected = async (context, token) =>
            {
                context.HttpContext.Response.ContentType = "application/json";

                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "Too many requests. Please try again later.",
                    error = "RATE_LIMIT_EXCEEDED"
                }, token);
            };



            // 🔹 DEFAULT POLICY (applies to all endpoints)
            options.AddFixedWindowLimiter("default", globalOptions =>
            {
                globalOptions.PermitLimit = globalSection.GetValue<int>("PermitLimit");
                globalOptions.Window = TimeSpan.FromSeconds(globalSection.GetValue<int>("WindowInSeconds"));
                globalOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                globalOptions.QueueLimit = 0;
            });

            // 🔹 GLOBAL POLICY
            options.AddPolicy("GlobalPolicy", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = globalSection.GetValue<int>("PermitLimit"),
                        Window = TimeSpan.FromSeconds(globalSection.GetValue<int>("WindowInSeconds")),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));

            // 🔹 AUTH POLICY (stricter - for login/register endpoints)
            options.AddPolicy("AuthPolicy", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = authSection.GetValue<int>("PermitLimit"),
                        Window = TimeSpan.FromSeconds(authSection.GetValue<int>("WindowInSeconds")),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));
        });

        return services;
    }
}