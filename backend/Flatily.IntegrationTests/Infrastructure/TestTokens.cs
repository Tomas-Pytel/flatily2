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

        public static string Create(Guid userId, string email)
        {
            SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor
            {
                Issuer = Issuer,
                Audience = Audience,
                Expires = DateTime.UtcNow.AddHours(1),
                Claims = new Dictionary<string, object>
                {
                    [JwtRegisteredClaimNames.Sub] = userId.ToString(),
                    ["email"] = email,
                },
                SigningCredentials = new SigningCredentials(SigningKey, SecurityAlgorithms.EcdsaSha256),
            };

            return new JsonWebTokenHandler().CreateToken(descriptor);
        }
    }
}
