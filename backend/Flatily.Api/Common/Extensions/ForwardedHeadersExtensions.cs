using Microsoft.AspNetCore.HttpOverrides;

namespace Flatily.Api.Common.Extensions
{
    public static class ForwardedHeadersExtensions
    {
        public static IServiceCollection AddAppForwardedHeaders(this IServiceCollection services)
        {
            return services.Configure<ForwardedHeadersOptions>(options =>
            {
                // Real client IP (for the rate limiter) and the original scheme (https).
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

                // Exactly one proxy (Azure Container Apps ingress) sits in front of the app.
                // Only the last X-Forwarded-For value is used, the one the ingress added.
                // Values a client sends itself stay on the left and are ignored.
                options.ForwardLimit = 1;

                // Ingress IPs are not fixed, so the default list (localhost only) would ignore the headers.
                // Safe only because the container is reachable through the ingress alone.
                options.KnownProxies.Clear();
                options.KnownIPNetworks.Clear();
            });
        }
    }
}
