using System.Net;
using Flatily.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Flatily.IntegrationTests.Cors
{
    // Only the configured web address may call the API from a browser.
    // No request here reaches the database, so no Testcontainers are needed.
    public class CorsTests : IClassFixture<CorsTests.CorsApiFactory>
    {
        private const string AllowedOrigin = "https://web.example.com";
        private const string AllowOriginHeader = "Access-Control-Allow-Origin";
        private const string Url = "/api/v1/me";

        private readonly CorsApiFactory _factory;

        public CorsTests(CorsApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Preflight_FromAllowedOrigin_IsAllowed()
        {
            HttpResponseMessage response = await SendPreflightAsync(AllowedOrigin);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            Assert.Equal(AllowedOrigin, Assert.Single(response.Headers.GetValues(AllowOriginHeader)));
            Assert.Contains(
                "authorization",
                Assert.Single(response.Headers.GetValues("Access-Control-Allow-Headers")),
                StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Preflight_FromOtherOrigin_IsNotAllowed()
        {
            HttpResponseMessage response = await SendPreflightAsync("https://evil.example.com");

            Assert.False(response.Headers.Contains(AllowOriginHeader));
        }

        // Without the header on errors the browser would hide the ProblemDetails from the web.
        [Fact]
        public async Task ErrorResponse_ForAllowedOrigin_HasCorsHeader()
        {
            HttpClient client = _factory.CreateClient();
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, Url);
            request.Headers.Add("Origin", AllowedOrigin);

            HttpResponseMessage response = await client.SendAsync(request, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Equal(AllowedOrigin, Assert.Single(response.Headers.GetValues(AllowOriginHeader)));
        }

        // The question a browser asks before a call with the Authorization header.
        private async Task<HttpResponseMessage> SendPreflightAsync(string origin)
        {
            HttpClient client = _factory.CreateClient();
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Options, Url);
            request.Headers.Add("Origin", origin);
            request.Headers.Add("Access-Control-Request-Method", "GET");
            request.Headers.Add("Access-Control-Request-Headers", "authorization");

            return await client.SendAsync(request, TestContext.Current.CancellationToken);
        }

        public class CorsApiFactory : WebApplicationFactory<Program>
        {
            protected override void ConfigureWebHost(IWebHostBuilder builder)
            {
                builder.UseEnvironment("Testing");
                builder.UseSetting("Supabase:Url", TestTokens.SupabaseUrl);

                // The slash at the end checks that a small mistake in the configuration does not matter.
                builder.UseSetting("Cors:AllowedOrigins:0", $"{AllowedOrigin}/");
            }
        }
    }
}
