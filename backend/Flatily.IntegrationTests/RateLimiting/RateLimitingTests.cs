using System.Net;
using Flatily.IntegrationTests.Infrastructure;

namespace Flatily.IntegrationTests.RateLimiting
{
    public class RateLimitingTests : IClassFixture<LowRateLimitApiFactory>
    {
        private readonly LowRateLimitApiFactory _factory;

        public RateLimitingTests(LowRateLimitApiFactory factory)
        {
            _factory = factory;
        }

        // Uses a factory with a limit of 2 requests, so the test needs only 3 calls.
        [Fact]
        public async Task RequestsOverLimit_ReturnTooManyRequestsAsProblemDetails()
        {
            var client = _factory.CreateClientFor(Guid.NewGuid());
            var cancellationToken = TestContext.Current.CancellationToken;

            for (var i = 0; i < LowRateLimitApiFactory.PermitLimit; i++)
            {
                var allowed = await client.GetAsync("/api/v1/does-not-exist", cancellationToken);
                Assert.Equal(HttpStatusCode.NotFound, allowed.StatusCode);
            }

            // One request over the limit.
            var rejected = await client.GetAsync("/api/v1/does-not-exist", cancellationToken);

            Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
            Assert.Equal("application/problem+json", rejected.Content.Headers.ContentType?.MediaType);
            Assert.True(rejected.Headers.Contains("Retry-After"));

            // Health endpoints skip the global limit, so live still works.
            var live = await client.GetAsync("/health/live", cancellationToken);
            Assert.Equal(HttpStatusCode.OK, live.StatusCode);
        }
    }
}
