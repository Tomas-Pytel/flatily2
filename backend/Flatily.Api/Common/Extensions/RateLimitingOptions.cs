namespace Flatily.Api.Common.Extensions
{
    // Values come from the "RateLimiting" section in appsettings.json.
    // On hosting they can be changed with env variables, e.g. RateLimiting__PermitLimit=200.
    public class RateLimitingOptions
    {
        public const string SectionName = "RateLimiting";

        // Requests per window for normal API calls.
        public int PermitLimit { get; set; } = 100;

        // Requests per window for /health/ready.
        public int HealthPermitLimit { get; set; } = 10;

        // Length of one window in seconds.
        public int WindowSeconds { get; set; } = 60;
    }
}
