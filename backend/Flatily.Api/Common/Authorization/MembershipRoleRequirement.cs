using Microsoft.AspNetCore.Authorization;

namespace Flatily.Api.Common.Authorization
{
    // Met when the current membership has one of the allowed roles.
    public class MembershipRoleRequirement : IAuthorizationRequirement
    {
        public MembershipRoleRequirement(params string[] allowedRoles)
        {
            AllowedRoles = allowedRoles;
        }

        public IReadOnlyCollection<string> AllowedRoles { get; }
    }
}
