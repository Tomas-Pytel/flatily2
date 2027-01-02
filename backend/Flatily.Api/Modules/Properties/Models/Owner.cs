using Flatily.Api.Common.Entities;

namespace Flatily.Api.Modules.Properties.Models
{
    public class Owner : Entity
    {
        public Owner(Guid userId, OwnerKind kind, string name)
        {
            UserId = userId;
            Kind = kind;
            Name = name;
        }

        public Guid UserId { get; set; }

        public OwnerKind Kind { get; set; }

        public string Name { get; set; }

        public string? Ico { get; set; }

        public string? Dic { get; set; }

        public Address Address { get; set; } = new Address();

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? Note { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset UpdatedAt { get; set; }

        public DateTimeOffset? DeletedAt { get; set; }
    }
}
