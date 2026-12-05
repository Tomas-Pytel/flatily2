using System.Net;
using Flatily.IntegrationTests.Infrastructure;

namespace Flatily.IntegrationTests.Health
{
    public class HealthEndpointTests : IClassFixture<FlatilyApiFactory>
    {
        private readonly FlatilyApiFactory _factory;

        public HealthEndpointTests(FlatilyApiFactory factory)
        {
            _factory = factory;
        }

        // Both endpoints return 200 "Healthy" when the database is up.
        [Theory]
        [InlineData("/health/live")]
        [InlineData("/health/ready")]
        public async Task Health_WithDatabaseAvailable_ReturnsHealthy(string path)
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync(path, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Healthy", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        }
    }
}
