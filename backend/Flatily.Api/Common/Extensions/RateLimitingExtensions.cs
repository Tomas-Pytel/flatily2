using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;

namespace Flatily.Api.Common.Extensions
{
    public static class RateLimitingExtensions
    {
        public const string HealthPath = "/health";

        private const int PermitLimit = 100;
        private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

        public static IServiceCollection AddGlobalRateLimiter(this IServiceCollection services)
        {
            return services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                {
                    if (context.Request.Path.StartsWithSegments(HealthPath))
                    {
                        return RateLimitPartition.GetNoLimiter(string.Empty);
                    }

                    var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                    return RateLimitPartition.GetFixedWindowLimiter(clientIp, _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = PermitLimit,
                        Window = Window,
                        QueueLimit = 0,
                    });
                });

                options.OnRejected = async (context, cancellationToken) =>
                {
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
                            Title = "Príliš veľa požiadaviek. Skúste to znova o chvíľu.",
                        },
                    });
                };
            });
        }
    }
}
