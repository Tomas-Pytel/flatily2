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

        [Fact]
        public async Task Health_WithDatabaseAvailable_ReturnsHealthy()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Healthy", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        }
    }
}
