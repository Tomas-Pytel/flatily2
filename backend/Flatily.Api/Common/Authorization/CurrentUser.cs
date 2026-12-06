namespace Flatily.Api.Common.Authorization
{
    // Who is calling the API in this request. Scoped: one instance per request.
    // Filled by CurrentMembershipMiddleware from the token and the memberships table.
    public class CurrentUser : ICurrentOrganization
    {
        public Guid? UserId { get; private set; }

        public Guid? MembershipId { get; private set; }

        public Guid? OrganizationId { get; private set; }

        // Role in the current organization (MembershipRole), never from the token.
        public string? Role { get; private set; }

        public Guid? TenantId { get; private set; }

        // users.platform_role = super_admin. Platform level, not a membership.
        public bool IsSuperAdmin { get; private set; }

        public bool IsAuthenticated => UserId is not null;

        // False for a signed-in user who is not a member of any organization yet.
        public bool HasMembership => MembershipId is not null;

        public void SetUser(Guid userId, bool isSuperAdmin)
        {
            UserId = userId;
            IsSuperAdmin = isSuperAdmin;
        }

        public void SetMembership(Guid membershipId, Guid organizationId, string role, Guid? tenantId)
        {
            MembershipId = membershipId;
            OrganizationId = organizationId;
            Role = role;
            TenantId = tenantId;
        }
    }
}
