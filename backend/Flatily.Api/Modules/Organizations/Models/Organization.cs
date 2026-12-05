using Flatily.Api.Common.Entities;

namespace Flatily.Api.Modules.Organizations.Models
{
    public class Organization : Entity, IHasTimestamps
    {
        public required string Name { get; set; }

        public string? Ico { get; set; }

        public string? Dic { get; set; }

        public string? ContactEmail { get; set; }

        public string? ContactPhone { get; set; }

        public Address Address { get; set; } = new();

        public string? LogoPath { get; set; }

        public string Status { get; set; } = OrganizationStatus.Active;

        public DateTimeOffset? DeletionRequestedAt { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset UpdatedAt { get; set; }
    }
}
