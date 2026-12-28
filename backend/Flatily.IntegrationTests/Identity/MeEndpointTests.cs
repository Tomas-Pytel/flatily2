using System.Net;
using System.Net.Http.Json;
using Flatily.Api.Modules.Identity.DTOs;
using Flatily.IntegrationTests.Infrastructure;

namespace Flatily.IntegrationTests.Identity
{
    public class MeEndpointTests : IClassFixture<FlatilyApiFactory>
    {
        private const string MePath = "/api/v1/me";

        private readonly FlatilyApiFactory _factory;

        public MeEndpointTests(FlatilyApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task WithoutToken_ReturnsUnauthorized()
        {
            HttpResponseMessage response = await _factory.CreateClient()
                .GetAsync(MePath, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task WithToken_ReturnsUser()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid userId = Guid.NewGuid();

            HttpResponseMessage response = await _factory.CreateClientFor(userId, "new@test.sk")
                .GetAsync(MePath, cancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            MeDto? me = await response.Content.ReadFromJsonAsync<MeDto>(cancellationToken);
            Assert.NotNull(me);
            Assert.Equal(userId, me.Id);
            Assert.Equal("new@test.sk", me.Email);
        }
    }
}
