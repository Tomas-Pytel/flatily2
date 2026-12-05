using Flatily.Api.Common.Entities;

namespace Flatily.Api.Modules.Identity.Models
{
    public class Membership : Entity, IOrganizationEntity, IHasTimestamps
    {
        public Guid OrganizationId { get; set; }

        public Guid UserId { get; set; }

        public required string Role { get; set; }

        public Guid? TenantId { get; set; }

        public string Status { get; set; } = MembershipStatus.Active;

        public DateTimeOffset? DeactivatedAt { get; set; }

        public Guid? DeactivatedBy { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset UpdatedAt { get; set; }
    }
}
