using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Flatily.Api.Common.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        // Supabase puts the user id (= users.id) into "sub". Use only behind [Authorize].
        public static Guid GetUserId(this ClaimsPrincipal user)
        {
            string userId = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? throw new InvalidOperationException("The token has no user id.");

            return Guid.Parse(userId);
        }
    }
}
