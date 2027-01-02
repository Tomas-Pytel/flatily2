using Flatily.Api.Infrastructure.Persistence;
using Flatily.Api.Modules.Identity.Models;
using Flatily.Api.Modules.Properties.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Flatily.Api.Modules.Properties.Configurations
{
    public class PropertyConfiguration : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {
            builder.ToTable("properties", table =>
            {
                table.HasCheckConstraint("ck_properties_kind", "kind in ('building', 'floor', 'unit')");
                table.HasCheckConstraint("ck_properties_type", "type in ('apartment', 'house', 'office', 'retail')");
                table.HasCheckConstraint("ck_properties_status",
                    "status in ('available', 'reserved', 'renovation', 'out_of_service', 'sold')");

                // Only a building has no parent, it points to itself and it has the address.
                table.HasCheckConstraint("ck_properties_parent_id", "(kind = 'building') = (parent_id is null)");
                table.HasCheckConstraint("ck_properties_building_id", "kind <> 'building' or building_id = id");
                table.HasCheckConstraint("ck_properties_address", "kind = 'building' or address_street is null");

                table.HasCheckConstraint("ck_properties_area_m2", "area_m2 >= 0");
                table.HasCheckConstraint("ck_properties_rooms", "rooms >= 0");
                table.HasCheckConstraint("ck_properties_purchase_price", "purchase_price >= 0");
                table.HasCheckConstraint("ck_properties_current_value", "current_value >= 0");
                table.HasCheckConstraint("ck_properties_offered_rent", "offered_rent >= 0");
                table.HasCheckConstraint("ck_properties_offered_deposit", "offered_deposit >= 0");
                table.HasCheckConstraint("ck_properties_estimated_monthly_costs", "estimated_monthly_costs >= 0");
            });

            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.Kind).HasConversion(new SnakeCaseEnumConverter<PropertyKind>());
            builder.Property(x => x.Type).HasConversion(new SnakeCaseEnumConverter<PropertyType>());
            builder.Property(x => x.Status)
                .HasConversion(new SnakeCaseEnumConverter<PropertyStatus>())
                .HasDefaultValue(PropertyStatus.Available);

            // No default country here: floors and units have no address, so the column must stay null.
            builder.OwnsOne(x => x.Address);

            builder.Property(x => x.AreaM2).HasColumnName("area_m2").HasPrecision(8, 2);
            builder.Property(x => x.PurchasePrice).HasPrecision(12, 2);
            builder.Property(x => x.CurrentValue).HasPrecision(12, 2);
            builder.Property(x => x.OfferedRent).HasPrecision(12, 2);
            builder.Property(x => x.OfferedDeposit).HasPrecision(12, 2);
            builder.Property(x => x.EstimatedMonthlyCosts).HasPrecision(12, 2);

            builder.Property(x => x.Features).HasDefaultValueSql("'{}'");

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            builder.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");

            builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Property>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Property>().WithMany().HasForeignKey(x => x.BuildingId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Owner>().WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.UserId).HasFilter("deleted_at is null");
        }
    }
}
