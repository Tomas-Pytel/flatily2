using Flatily.Api.Common.Authorization;

namespace Flatily.Api.Common.Middleware
{
    public static class CurrentMembershipExtensions
    {
        public static IServiceCollection AddCurrentMembership(this IServiceCollection services)
        {
            services.AddScoped<CurrentUser>();

            return services;
        }

        public static IApplicationBuilder UseCurrentMembership(this IApplicationBuilder app)
        {
            return app.UseMiddleware<CurrentMembershipMiddleware>();
        }
    }
}
