using System.Net;
using Flatily.Api.Modules.Identity.Models;
using Flatily.Api.Modules.Organizations.Models;
using Flatily.IntegrationTests.Infrastructure;

namespace Flatily.IntegrationTests.Authorization
{
    // The whole HTTP pipeline with a real policy: token, membership middleware, authorization.
    public class RoleEndpointTests : IClassFixture<FlatilyApiFactory>
    {
        private readonly FlatilyApiFactory _factory;

        public RoleEndpointTests(FlatilyApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task WithoutToken_ReturnsUnauthorized()
        {
            HttpResponseMessage response = await _factory.CreateClient()
                .GetAsync(TestEndpointsController.AdminOnlyPath, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Theory]
        [InlineData(MembershipRole.Manager)]
        [InlineData(MembershipRole.Tenant)]
        public async Task WrongRole_ReturnsForbiddenAsProblemDetails(string role)
        {
            Guid userId = await SeedMemberAsync(role);

            HttpResponseMessage response = await _factory.CreateClientFor(userId)
                .GetAsync(TestEndpointsController.AdminOnlyPath, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        }

        // Signed in, but not a member anywhere: no role, so no access.
        [Fact]
        public async Task NoMembership_ReturnsForbidden()
        {
            HttpResponseMessage response = await _factory.CreateClientFor(Guid.NewGuid())
                .GetAsync(TestEndpointsController.AdminOnlyPath, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task RightRole_ReturnsOk()
        {
            Guid userId = await SeedMemberAsync(MembershipRole.Admin);

            HttpResponseMessage response = await _factory.CreateClientFor(userId)
                .GetAsync(TestEndpointsController.AdminOnlyPath, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        private async Task<Guid> SeedMemberAsync(string role)
        {
            User user = new User(Guid.NewGuid(), $"{Guid.NewGuid()}@test.sk");
            Organization organization = new Organization { Name = "Test" };

            await _factory.SeedAsync(user, organization, new Membership
            {
                OrganizationId = organization.Id,
                UserId = user.Id,
                Role = role,
                // ck_memberships_tenant_id: a tenant membership must point to a tenant.
                // TODO M1: seed a real tenant once the tenants table has a foreign key.
                TenantId = role == MembershipRole.Tenant ? Guid.NewGuid() : null,
            });

            return user.Id;
        }
    }
}
