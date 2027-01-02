using Flatily.Api.Common.Entities;
using Flatily.Api.Infrastructure.Persistence;
using Flatily.Api.Modules.Identity.Models;
using Flatily.Api.Modules.Properties.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Flatily.Api.Modules.Properties.Configurations
{
    public class OwnerConfiguration : IEntityTypeConfiguration<Owner>
    {
        public void Configure(EntityTypeBuilder<Owner> builder)
        {
            builder.ToTable("owners", table =>
            {
                table.HasCheckConstraint("ck_owners_kind", "kind in ('person', 'company')");
            });

            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.Kind).HasConversion(new SnakeCaseEnumConverter<OwnerKind>());

            // The address is not a separate table, its columns are in owners (address_street, ...).
            builder.OwnsOne(x => x.Address, address =>
            {
                address.Property(x => x.Country).HasDefaultValue(Address.DefaultCountry);
            });
            builder.Navigation(x => x.Address).IsRequired();

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            builder.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");

            builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.UserId).HasFilter("deleted_at is null");
        }
    }
}
