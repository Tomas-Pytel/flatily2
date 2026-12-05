using System.Security.Claims;
using Flatily.Api.Common.Authorization;
using Flatily.Api.Modules.Identity.Models;
using Flatily.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Flatily.IntegrationTests.Authorization
{
    // Checks the policies against the role matrix in chapter 3,
    // using the real DI setup of the API but without HTTP.
    public class PoliciesTests : IClassFixture<FlatilyApiFactory>
    {
        private readonly FlatilyApiFactory _factory;

        public PoliciesTests(FlatilyApiFactory factory)
        {
            _factory = factory;
        }

        [Theory]
        [InlineData(Policies.Admin, MembershipRole.Admin, true)]
        [InlineData(Policies.Admin, MembershipRole.Manager, false)]
        [InlineData(Policies.Admin, MembershipRole.Tenant, false)]
        [InlineData(Policies.Manager, MembershipRole.Admin, true)]
        [InlineData(Policies.Manager, MembershipRole.Manager, true)]
        [InlineData(Policies.Manager, MembershipRole.Tenant, false)]
        [InlineData(Policies.Tenant, MembershipRole.Admin, false)]
        [InlineData(Policies.Tenant, MembershipRole.Manager, false)]
        [InlineData(Policies.Tenant, MembershipRole.Tenant, true)]
        [InlineData(Policies.Member, MembershipRole.Admin, true)]
        [InlineData(Policies.Member, MembershipRole.Manager, true)]
        [InlineData(Policies.Member, MembershipRole.Tenant, true)]
        [InlineData(Policies.SuperAdmin, MembershipRole.Admin, false)]
        [InlineData(Policies.Admin, null, false)]
        [InlineData(Policies.Manager, null, false)]
        [InlineData(Policies.Member, null, false)]
        public async Task Policy_FollowsRoleMatrix(string policy, string? role, bool expected)
        {
            var succeeded = await AuthorizeAsync(policy, role, isSuperAdmin: false);

            Assert.Equal(expected, succeeded);
        }

        // Super admin has the platform section, but no business data of organizations.
        [Theory]
        [InlineData(Policies.SuperAdmin, true)]
        [InlineData(Policies.Admin, false)]
        [InlineData(Policies.Manager, false)]
        [InlineData(Policies.Member, false)]
        public async Task SuperAdminWithoutMembership_HasOnlyPlatformAccess(string policy, bool expected)
        {
            var succeeded = await AuthorizeAsync(policy, role: null, isSuperAdmin: true);

            Assert.Equal(expected, succeeded);
        }

        [Theory]
        [InlineData(Policies.Admin)]
        [InlineData(Policies.Manager)]
        [InlineData(Policies.Tenant)]
        [InlineData(Policies.Member)]
        [InlineData(Policies.SuperAdmin)]
        public async Task AnonymousUser_FailsEveryPolicy(string policy)
        {
            using var scope = _factory.Services.CreateScope();
            var authorizationService = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();

            var result = await authorizationService.AuthorizeAsync(new ClaimsPrincipal(new ClaimsIdentity()), policy);

            Assert.False(result.Succeeded);
        }

        // Endpoints without [Authorize] still need a signed-in user.
        [Fact]
        public async Task FallbackPolicy_RequiresAuthenticatedUser()
        {
            var policyProvider = _factory.Services.GetRequiredService<IAuthorizationPolicyProvider>();

            var fallback = await policyProvider.GetFallbackPolicyAsync();

            Assert.NotNull(fallback);
            Assert.Contains(fallback.Requirements, r => r is DenyAnonymousAuthorizationRequirement);
        }

        private async Task<bool> AuthorizeAsync(string policy, string? role, bool isSuperAdmin)
        {
            using var scope = _factory.Services.CreateScope();

            var currentUser = scope.ServiceProvider.GetRequiredService<CurrentUser>();
            currentUser.SetUser(Guid.NewGuid(), isSuperAdmin);
            if (role is not null)
            {
                currentUser.SetMembership(Guid.NewGuid(), Guid.NewGuid(), role, null);
            }

            var principal = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim("sub", currentUser.UserId!.Value.ToString())],
                authenticationType: "Test"));

            var authorizationService = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();
            var result = await authorizationService.AuthorizeAsync(principal, policy);

            return result.Succeeded;
        }
    }
}
