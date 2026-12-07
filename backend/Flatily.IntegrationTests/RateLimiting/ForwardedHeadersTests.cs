using System.Net;
using Flatily.IntegrationTests.Infrastructure;

namespace Flatily.IntegrationTests.RateLimiting
{
    // Anonymous requests are counted per client IP from X-Forwarded-For (set by the hosting proxy).
    // Each test uses its own IPs, because tests in this class share one rate limiter.
    public class ForwardedHeadersTests : IClassFixture<LowRateLimitApiFactory>
    {
        private const string Url = "/api/v1/does-not-exist";

        private readonly LowRateLimitApiFactory _factory;

        public ForwardedHeadersTests(LowRateLimitApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task DifferentForwardedIps_HaveSeparateLimits()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            HttpClient client = _factory.CreateClient();

            for (int i = 0; i < LowRateLimitApiFactory.PermitLimit; i++)
            {
                await SendAsync(client, "203.0.113.10", cancellationToken);
            }

            HttpResponseMessage firstRejected = await SendAsync(client, "203.0.113.10", cancellationToken);
            HttpResponseMessage secondAllowed = await SendAsync(client, "203.0.113.11", cancellationToken);

            // Not rate limited: anonymous requests get 401 from the fallback policy, not 429.
            Assert.Equal(HttpStatusCode.TooManyRequests, firstRejected.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, secondAllowed.StatusCode);
        }

        // Only the last value (added by the proxy) counts.
        // A client that changes the values on the left cannot get a new limit.
        [Fact]
        public async Task SpoofedForwardedIp_DoesNotBypassLimit()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            HttpClient client = _factory.CreateClient();

            for (int i = 0; i < LowRateLimitApiFactory.PermitLimit; i++)
            {
                await SendAsync(client, $"198.51.100.{i}, 203.0.113.20", cancellationToken);
            }

            HttpResponseMessage rejected = await SendAsync(client, "198.51.100.99, 203.0.113.20", cancellationToken);

            Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        }

        private static async Task<HttpResponseMessage> SendAsync(
            HttpClient client,
            string forwardedFor,
            CancellationToken cancellationToken)
        {
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Url);
            request.Headers.Add("X-Forwarded-For", forwardedFor);

            return await client.SendAsync(request, cancellationToken);
        }
    }
}
