using Flatily.Api.Modules.Identity.Services;
using Flatily.Api.Modules.Identity.Services.Interfaces;

namespace Flatily.Api.Modules.Identity
{
    public static class IdentityModuleExtensions
    {
        public static IServiceCollection AddIdentityModule(this IServiceCollection services)
        {
            services.AddScoped<IMeService, MeService>();

            return services;
        }
    }
}
