using System.Net;
using Flatily.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Flatily.IntegrationTests.Health
{
    // The liveness probe must not depend on the database: without a connection string
    // the app still runs, so /health/live must return 200 and not restart the container.
    public class LivenessWithoutDatabaseTests : IClassFixture<LivenessWithoutDatabaseTests.NoDatabaseApiFactory>
    {
        private readonly NoDatabaseApiFactory _factory;

        public LivenessWithoutDatabaseTests(NoDatabaseApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Live_WithoutConnectionString_ReturnsHealthy()
        {
            HttpClient client = _factory.CreateClient();

            HttpResponseMessage response = await client.GetAsync("/health/live", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Healthy", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        }

        // No Testcontainers and no ConnectionStrings:DefaultConnection.
        public class NoDatabaseApiFactory : WebApplicationFactory<Program>
        {
            protected override void ConfigureWebHost(IWebHostBuilder builder)
            {
                builder.UseEnvironment("Testing");
                builder.UseSetting("Supabase:Url", TestTokens.SupabaseUrl);
            }
        }
    }
}
