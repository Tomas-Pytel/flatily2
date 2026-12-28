using System.Threading.RateLimiting;
using Flatily.Api.Common.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Flatily.Api.Common.Extensions
{
    public static class RateLimitingExtensions
    {
        public const string HealthPolicy = "health";

        public static IServiceCollection AddGlobalRateLimiter(this IServiceCollection services)
        {
            services.AddOptions<RateLimitingOptions>()
                .BindConfiguration(RateLimitingOptions.SectionName);

            return services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                // Global limit for every request.
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                {
                    // Health endpoints skip the global limit.
                    // /health/ready has its own policy below. Both limits would apply otherwise.
                    if (context.Request.Path.StartsWithSegments(HealthCheckExtensions.BasePath))
                    {
                        return RateLimitPartition.GetNoLimiter(string.Empty);
                    }

                    var settings = GetSettings(context);

                    // One counter per signed-in user, or per IP for anonymous requests.
                    return RateLimitPartition.GetFixedWindowLimiter(
                        GetPartitionKey(context),
                        _ => CreateWindow(settings.PermitLimit, settings.WindowSeconds));
                });

                // Stricter limit, used only by /health/ready.
                options.AddPolicy(HealthPolicy, context =>
                {
                    var settings = GetSettings(context);

                    return RateLimitPartition.GetFixedWindowLimiter(
                        GetClientIp(context),
                        _ => CreateWindow(settings.HealthPermitLimit, settings.WindowSeconds));
                });

                // Runs when a request is over the limit: returns 429 as ProblemDetails.
                options.OnRejected = async (context, cancellationToken) =>
                {
                    // Tells the client how many seconds to wait.
                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    {
                        context.HttpContext.Response.Headers.RetryAfter =
                            ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
                    }

                    var problemDetailsService = context.HttpContext.RequestServices
                        .GetRequiredService<IProblemDetailsService>();

                    await problemDetailsService.WriteAsync(new ProblemDetailsContext
                    {
                        HttpContext = context.HttpContext,
                        ProblemDetails = new ProblemDetails
                        {
                            Status = StatusCodes.Status429TooManyRequests,
                            Title = ProblemTitles.TooManyRequests,
                        },
                    });
                };
            });
        }

        // Read per request from DI, because the limiter is configured before DI is built.
        // A limiter is created once per IP, so a config change needs an app restart.
        private static RateLimitingOptions GetSettings(HttpContext context)
        {
            return context.RequestServices.GetRequiredService<IOptions<RateLimitingOptions>>().Value;
        }

        // Runs after UseAuthentication, so a valid token is already read.
        // An invalid token is not authenticated and falls back to the IP.
        private static string GetPartitionKey(HttpContext context)
        {
            string? userId = context.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (context.User.Identity?.IsAuthenticated == true && !string.IsNullOrEmpty(userId))
            {
                return $"user:{userId}";
            }

            return $"ip:{GetClientIp(context)}";
        }

        // Behind the hosting proxy UseForwardedHeaders has already set the real client IP here.
        private static string GetClientIp(HttpContext context)
        {
            return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }

        // Fixed window: N requests per window, then 429 until the window ends.
        // QueueLimit = 0 means extra requests are rejected at once, not queued.
        private static FixedWindowRateLimiterOptions CreateWindow(int permitLimit, int windowSeconds)
        {
            return new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromSeconds(windowSeconds),
                QueueLimit = 0,
            };
        }
    }
}
