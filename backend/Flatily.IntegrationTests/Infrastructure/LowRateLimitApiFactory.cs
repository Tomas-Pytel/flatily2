using Microsoft.AspNetCore.Hosting;

namespace Flatily.IntegrationTests.Infrastructure
{
    // Same API and database as FlatilyApiFactory, only with a low rate limit for tests.
    public class LowRateLimitApiFactory : FlatilyApiFactory
    {
        public const int PermitLimit = 2;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.UseSetting("RateLimiting:PermitLimit", PermitLimit.ToString());
        }
    }
}
