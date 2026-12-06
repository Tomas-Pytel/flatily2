using Flatily.Api.Common.Authorization;

namespace Flatily.Api.Common.Middleware
{
    public static class CurrentMembershipExtensions
    {
        public static IServiceCollection AddCurrentMembership(this IServiceCollection services)
        {
            services.AddScoped<CurrentUser>();

            // Same instance as CurrentUser, so the value set by the middleware is seen everywhere.
            services.AddScoped<ICurrentOrganization>(serviceProvider => serviceProvider.GetRequiredService<CurrentUser>());

            return services;
        }

        public static IApplicationBuilder UseCurrentMembership(this IApplicationBuilder app)
        {
            return app.UseMiddleware<CurrentMembershipMiddleware>();
        }
    }
}
