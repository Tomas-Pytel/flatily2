namespace Flatily.Api.Common.Authorization
{
    // Policy names for [Authorize(Policy = Policies.X)]. Roles follow chapter 3 of the spec.
    public static class Policies
    {
        // Organization, users, templates.
        public const string Admin = "Admin";

        // Properties, tenants, leases, finance, maintenance. Admin has all manager rights.
        public const string Manager = "Manager";

        // Tenant portal: only own lease, payments, documents.
        public const string Tenant = "Tenant";

        // Any role in the current organization (e.g. own notifications).
        public const string Member = "Member";

        // Platform section. Not a membership, a flag on the user.
        public const string SuperAdmin = "SuperAdmin";
    }
}
