using Flatily.Api.Modules.Identity.Models;
using Microsoft.AspNetCore.Authorization;

namespace Flatily.Api.Common.Authorization
{
    public static class AuthorizationExtensions
    {
        public static IServiceCollection AddAppAuthorization(this IServiceCollection services)
        {
            services.AddScoped<IAuthorizationHandler, CurrentUserAuthorizationHandler>();

            services.AddAuthorizationBuilder()
                // Every endpoint needs a signed-in user unless it has [AllowAnonymous].
                // A forgotten [Authorize] on a new controller is then safe by default.
                .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build())
                .AddPolicy(Policies.Admin, policy => policy
                    .RequireAuthenticatedUser()
                    .AddRequirements(new MembershipRoleRequirement(MembershipRole.Admin)))
                .AddPolicy(Policies.Manager, policy => policy
                    .RequireAuthenticatedUser()
                    .AddRequirements(new MembershipRoleRequirement(MembershipRole.Admin, MembershipRole.Manager)))
                .AddPolicy(Policies.Tenant, policy => policy
                    .RequireAuthenticatedUser()
                    .AddRequirements(new MembershipRoleRequirement(MembershipRole.Tenant)))
                .AddPolicy(Policies.Member, policy => policy
                    .RequireAuthenticatedUser()
                    .AddRequirements(new MembershipRoleRequirement(
                        MembershipRole.Admin, MembershipRole.Manager, MembershipRole.Tenant)))
                .AddPolicy(Policies.SuperAdmin, policy => policy
                    .RequireAuthenticatedUser()
                    .AddRequirements(new SuperAdminRequirement()));

            return services;
        }
    }
}
