using Microsoft.AspNetCore.Authorization;

namespace Flatily.Api.Common.Authorization
{
    public static class AuthorizationExtensions
    {
        public static IServiceCollection AddAppAuthorization(this IServiceCollection services)
        {
            services.AddAuthorizationBuilder()
                // Every endpoint needs a signed-in user unless it has [AllowAnonymous].
                // A forgotten [Authorize] on a new controller is then safe by default.
                .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build());

            return services;
        }
    }
}
