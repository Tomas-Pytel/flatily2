using System.Net;
using Flatily.IntegrationTests.Infrastructure;

namespace Flatily.IntegrationTests.ErrorHandling
{
    public class ProblemDetailsTests : IClassFixture<FlatilyApiFactory>
    {
        private readonly FlatilyApiFactory _factory;

        public ProblemDetailsTests(FlatilyApiFactory factory)
        {
            _factory = factory;
        }

        // An unknown URL must return 404 as ProblemDetails, not an empty body.
        [Fact]
        public async Task UnknownPath_ReturnsNotFoundAsProblemDetails()
        {
            var client = _factory.CreateClientFor(Guid.NewGuid());

            var response = await client.GetAsync("/api/v1/does-not-exist", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        }

        // Without a token every URL returns 401 (fallback policy), so anonymous callers
        // cannot even find out which URLs exist.
        [Fact]
        public async Task NoToken_ReturnsUnauthorizedAsProblemDetails()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/v1/does-not-exist", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        }
    }
}
