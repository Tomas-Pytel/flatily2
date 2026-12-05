namespace Flatily.Api.Modules.Identity.DTOs
{
    // Membership is null for a signed-in user who is not a member of any organization yet.
    public record MeDto(
        Guid Id,
        string Email,
        string? FullName,
        bool IsSuperAdmin,
        MeMembershipDto? Membership
    );

    public record MeMembershipDto(
        Guid OrganizationId,
        string OrganizationName,
        string Role,
        Guid? TenantId
    );
}
