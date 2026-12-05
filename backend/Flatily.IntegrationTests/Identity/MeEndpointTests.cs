using System.Net;
using System.Net.Http.Json;
using Flatily.Api.Infrastructure.Persistence;
using Flatily.Api.Modules.Identity.DTOs;
using Flatily.Api.Modules.Identity.Models;
using Flatily.Api.Modules.Organizations.Models;
using Flatily.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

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
        public async Task FirstCall_CreatesUserWithoutMembership()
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
            Assert.False(me.IsSuperAdmin);
            Assert.Null(me.Membership);
            Assert.Equal(1, await CountUsersAsync(userId, cancellationToken));
        }

        // A retry after a network error and two parallel calls must not create a second row.
        [Fact]
        public async Task RepeatedAndParallelCalls_CreateOneUser()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid userId = Guid.NewGuid();
            HttpClient client = _factory.CreateClientFor(userId);

            HttpResponseMessage[] parallel = await Task.WhenAll(
                client.GetAsync(MePath, cancellationToken),
                client.GetAsync(MePath, cancellationToken));
            HttpResponseMessage repeated = await client.GetAsync(MePath, cancellationToken);

            Assert.All(parallel, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
            Assert.Equal(HttpStatusCode.OK, repeated.StatusCode);
            Assert.Equal(1, await CountUsersAsync(userId, cancellationToken));
        }

        // Email is a copy from Supabase: a changed email in the token updates the row.
        [Fact]
        public async Task ChangedEmailInToken_UpdatesUser()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid userId = Guid.NewGuid();
            await _factory.SeedAsync(new User(userId, "old@test.sk"));

            HttpResponseMessage response = await _factory.CreateClientFor(userId, "changed@test.sk")
                .GetAsync(MePath, cancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            using IServiceScope scope = _factory.Services.CreateScope();
            AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            User user = await dbContext.Users.AsNoTracking().SingleAsync(u => u.Id == userId, cancellationToken);
            Assert.Equal("changed@test.sk", user.Email);
            Assert.True(user.UpdatedAt > user.CreatedAt);
        }

        [Fact]
        public async Task ActiveMembership_ReturnsOrganizationAndRole()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            User user = new User(Guid.NewGuid(), "member@test.sk") { FullName = "Ján Novák" };
            Organization organization = new Organization { Name = "Správa Novák" };
            await _factory.SeedAsync(user, organization, new Membership
            {
                OrganizationId = organization.Id,
                UserId = user.Id,
                Role = MembershipRole.Admin,
            });

            MeDto? me = await _factory.CreateClientFor(user.Id, user.Email)
                .GetFromJsonAsync<MeDto>(MePath, cancellationToken);

            Assert.NotNull(me);
            Assert.Equal("Ján Novák", me.FullName);
            Assert.NotNull(me.Membership);
            Assert.Equal(organization.Id, me.Membership.OrganizationId);
            Assert.Equal("Správa Novák", me.Membership.OrganizationName);
            Assert.Equal(MembershipRole.Admin, me.Membership.Role);
        }

        [Fact]
        public async Task DeactivatedMembership_ReturnsForbidden()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            User user = new User(Guid.NewGuid(), "deactivated@test.sk");
            Organization organization = new Organization { Name = "Test" };
            await _factory.SeedAsync(user, organization, new Membership
            {
                OrganizationId = organization.Id,
                UserId = user.Id,
                Role = MembershipRole.Manager,
                Status = MembershipStatus.Deactivated,
                DeactivatedAt = DateTimeOffset.UtcNow,
            });

            HttpResponseMessage response = await _factory.CreateClientFor(user.Id, user.Email)
                .GetAsync(MePath, cancellationToken);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        private async Task<int> CountUsersAsync(Guid userId, CancellationToken cancellationToken)
        {
            using IServiceScope scope = _factory.Services.CreateScope();
            AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            return await dbContext.Users.CountAsync(u => u.Id == userId, cancellationToken);
        }
    }
}
