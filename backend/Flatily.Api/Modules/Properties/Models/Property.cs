using Flatily.Api.Common.Entities;

namespace Flatily.Api.Modules.Properties.Models
{
    public class Property : Entity
    {
        public Property(Guid userId, PropertyKind kind, string name)
        {
            UserId = userId;
            Kind = kind;
            Name = name;

            // A building points to itself. For a floor and a unit the service sets the building.
            if (kind == PropertyKind.Building)
            {
                BuildingId = Id;
            }
        }

        public Guid UserId { get; set; }

        // Null only for a building.
        public Guid? ParentId { get; set; }

        public Guid BuildingId { get; set; }

        public PropertyKind Kind { get; set; }

        public PropertyType? Type { get; set; }

        public string Name { get; set; }

        // Only a building has an address. Floors and units inherit it.
        public Address? Address { get; set; }

        public string? UnitNumber { get; set; }

        public short? FloorNumber { get; set; }

        public decimal? AreaM2 { get; set; }

        public short? Rooms { get; set; }

        public PropertyStatus Status { get; set; } = PropertyStatus.Available;

        // Null means the owner is inherited from the parent.
        public Guid? OwnerId { get; set; }

        public decimal? PurchasePrice { get; set; }

        public decimal? CurrentValue { get; set; }

        public decimal? OfferedRent { get; set; }

        public decimal? OfferedDeposit { get; set; }

        public decimal? EstimatedMonthlyCosts { get; set; }

        public List<string> Features { get; set; } = new List<string>();

        public string? Note { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset UpdatedAt { get; set; }

        public DateTimeOffset? DeletedAt { get; set; }
    }
}
