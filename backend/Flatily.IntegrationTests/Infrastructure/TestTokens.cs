using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Flatily.IntegrationTests.Infrastructure
{
    // Creates tokens like Supabase does, but signed with a key that exists only in tests.
    public static class TestTokens
    {
        public const string SupabaseUrl = "https://test.supabase.co";
        public const string Issuer = SupabaseUrl + "/auth/v1";
        public const string Audience = "authenticated";

        // The API in tests trusts this key instead of the Supabase JWKS.
        public static readonly ECDsaSecurityKey SigningKey = new(ECDsa.Create(ECCurve.NamedCurves.nistP256))
        {
            KeyId = "test-key",
        };

        public static string Create(
            Guid userId,
            string issuer = Issuer,
            string audience = Audience,
            DateTime? expires = null,
            SecurityKey? signingKey = null,
            string? email = null)
        {
            var now = DateTime.UtcNow;
            var expiresAt = expires ?? now.AddHours(1);

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = issuer,
                Audience = audience,
                IssuedAt = expiresAt < now ? expiresAt.AddHours(-1) : now,
                NotBefore = expiresAt < now ? expiresAt.AddHours(-1) : now,
                Expires = expiresAt,
                Claims = new Dictionary<string, object>
                {
                    [JwtRegisteredClaimNames.Sub] = userId.ToString(),
                    ["role"] = "authenticated",
                    ["email"] = email ?? $"{userId}@test.sk",
                },
                SigningCredentials = new SigningCredentials(
                    signingKey ?? SigningKey,
                    SecurityAlgorithms.EcdsaSha256),
            };

            return new JsonWebTokenHandler().CreateToken(descriptor);
        }
    }
}
