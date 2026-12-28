using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Flatily.Api.Infrastructure.Authentication
{
    public static class AuthenticationExtensions
    {
        // Supabase gives this audience to tokens of signed-in users.
        private const string Audience = "authenticated";

        public static IServiceCollection AddSupabaseAuthentication(this IServiceCollection services)
        {
            // The app does not start without a valid https URL.
            services.AddOptions<SupabaseOptions>()
                .BindConfiguration(SupabaseOptions.SectionName)
                .Validate(
                    options => Uri.TryCreate(options.Url, UriKind.Absolute, out var uri)
                        && uri.Scheme == Uri.UriSchemeHttps,
                    "Supabase:Url must be an absolute https URL.")
                .ValidateOnStart();

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer();

            services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<SupabaseOptions>>((options, supabase) =>
                {
                    var issuer = supabase.Value.Issuer;

                    // Downloads <issuer>/.well-known/openid-configuration and the public keys (JWKS).
                    // Keys are cached and refreshed when Supabase rotates them.
                    options.Authority = issuer;

                    // Keep claim names as in the token ("sub" stays "sub").
                    options.MapInboundClaims = false;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        // Token from another Supabase project has a different issuer.
                        ValidateIssuer = true,
                        ValidIssuer = issuer,

                        // Rejects tokens that are not for a signed-in user (e.g. the anon key).
                        ValidateAudience = true,
                        ValidAudience = Audience,

                        // Expired tokens are rejected. Small tolerance for clock differences.
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(30),

                        // Signature must be valid and only ES256 is allowed.
                        // The token cannot switch to a weaker algorithm in its header.
                        ValidateIssuerSigningKey = true,
                        ValidAlgorithms = [SecurityAlgorithms.EcdsaSha256],
                    };
                });

            return services;
        }
    }
}
