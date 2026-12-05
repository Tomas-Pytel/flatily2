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

        // All test clients share one IP, so this proves the counter is per user, not per IP.
        [Fact]
        public async Task UserOverLimit_DoesNotBlockOtherUser()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            HttpClient first = _factory.CreateClientFor(Guid.NewGuid());
            HttpClient second = _factory.CreateClientFor(Guid.NewGuid());

            for (int i = 0; i < LowRateLimitApiFactory.PermitLimit; i++)
            {
                await first.GetAsync("/api/v1/does-not-exist", cancellationToken);
            }

            HttpResponseMessage firstRejected = await first.GetAsync("/api/v1/does-not-exist", cancellationToken);
            HttpResponseMessage secondAllowed = await second.GetAsync("/api/v1/does-not-exist", cancellationToken);

            Assert.Equal(HttpStatusCode.TooManyRequests, firstRejected.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, secondAllowed.StatusCode);
        }

        // Anonymous requests are counted per IP and do not use up a user's limit.
        [Fact]
        public async Task AnonymousOverLimit_DoesNotBlockSignedInUser()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            HttpClient anonymous = _factory.CreateClient();
            HttpClient user = _factory.CreateClientFor(Guid.NewGuid());

            for (int i = 0; i < LowRateLimitApiFactory.PermitLimit; i++)
            {
                await anonymous.GetAsync("/api/v1/does-not-exist", cancellationToken);
            }

            HttpResponseMessage anonymousRejected = await anonymous.GetAsync("/api/v1/does-not-exist", cancellationToken);
            HttpResponseMessage userAllowed = await user.GetAsync("/api/v1/does-not-exist", cancellationToken);

            Assert.Equal(HttpStatusCode.TooManyRequests, anonymousRejected.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, userAllowed.StatusCode);
        }
    }
}
