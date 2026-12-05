using Flatily.Api.Infrastructure.Persistence;

namespace Flatily.Api.Common.Extensions
{
    public static class HealthCheckExtensions
    {
        public const string BasePath = "/health";
        public const string LivePath = "/health/live";
        public const string ReadyPath = "/health/ready";

        // Checks with this tag run only on the ready endpoint.
        private const string ReadyTag = "ready";

        public static IServiceCollection AddAppHealthChecks(this IServiceCollection services)
        {
            // Tries to connect to the database.
            services.AddHealthChecks()
                .AddDbContextCheck<AppDbContext>("database", tags: [ReadyTag]);

            return services;
        }

        public static WebApplication MapAppHealthChecks(this WebApplication app)
        {
            // Live: runs no checks, only says the app is running.
            // The hosting probe calls this, so a database outage does not restart the app.
            app.MapHealthChecks(LivePath, new()
            {
                Predicate = _ => false,
            }).AllowAnonymous();

            // Health endpoints are public (AllowAnonymous), the rest of the API needs a token.
            // Ready: checks the database. It has its own strict rate limit,
            // because every call uses a database connection.
            app.MapHealthChecks(ReadyPath, new()
            {
                Predicate = check => check.Tags.Contains(ReadyTag),
            })
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitingExtensions.HealthPolicy);

            return app;
        }
    }
}
