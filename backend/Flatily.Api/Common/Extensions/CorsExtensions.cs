using Microsoft.AspNetCore.Cors.Infrastructure;

namespace Flatily.Api.Common.Extensions
{
    public static class CorsExtensions
    {
        // Web addresses that may call the API from a browser.
        // On hosting set the env variable Cors__AllowedOrigins__0 (then __1, __2...).
        private const string AllowedOriginsKey = "Cors:AllowedOrigins";

        public static IServiceCollection AddAppCors(this IServiceCollection services)
        {
            services.AddCors();

            services.AddOptions<CorsOptions>()
                .Configure<IConfiguration>((options, configuration) =>
                {
                    string[] origins = configuration.GetSection(AllowedOriginsKey).Get<string[]>() ?? [];

                    // No AllowCredentials: the API uses the Authorization header, not cookies.
                    options.AddDefaultPolicy(policy => policy
                        // The browser sends the origin without a slash at the end.
                        .WithOrigins(origins.Select(origin => origin.TrimEnd('/')).ToArray())
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        // The browser remembers the preflight answer and does not ask before every call.
                        .SetPreflightMaxAge(TimeSpan.FromMinutes(10)));
                });

            return services;
        }
    }
}
