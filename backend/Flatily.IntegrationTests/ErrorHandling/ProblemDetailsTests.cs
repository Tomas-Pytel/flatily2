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
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/v1/does-not-exist", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        }
    }
}
