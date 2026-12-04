using Flatily.Api.Common.Entities;
using Flatily.Api.Modules.Organizations.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Flatily.Api.Modules.Organizations.Configurations
{
    public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
    {
        public void Configure(EntityTypeBuilder<Organization> builder)
        {
            builder.ToTable("organizations", t =>
            {
                t.HasCheckConstraint(
                    "ck_organizations_status",
                    $"status in ('{OrganizationStatus.Active}', '{OrganizationStatus.Suspended}', '{OrganizationStatus.PendingDeletion}')");
                t.HasCheckConstraint(
                    "ck_organizations_deletion_requested_at",
                    $"(status = '{OrganizationStatus.PendingDeletion}') = (deletion_requested_at is not null)");
            });

            builder.Property(x => x.Name).IsRequired();

            builder.ComplexProperty(x => x.Address, address =>
            {
                address.Property(a => a.Country)
                    .IsRequired()
                    .HasDefaultValue(Address.DefaultCountry);
            });

            builder.Property(x => x.Status)
                .IsRequired()
                .HasDefaultValue(OrganizationStatus.Active);

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            builder.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");
        }
    }
}
