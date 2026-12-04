using Flatily.Api.Modules.Identity.Models;
using Flatily.Api.Modules.Organizations.Models;
using Flatily.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Flatily.Api.Modules.Identity.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.ToTable("memberships", t =>
            {
                t.HasCheckConstraint(
                    "ck_memberships_role",
                    $"role in ('{MembershipRole.Admin}', '{MembershipRole.Manager}', '{MembershipRole.Tenant}')");
                t.HasCheckConstraint(
                    "ck_memberships_status",
                    $"status in ('{MembershipStatus.Active}', '{MembershipStatus.Deactivated}')");
                t.HasCheckConstraint(
                    "ck_memberships_tenant_id",
                    $"(role = '{MembershipRole.Tenant}') = (tenant_id is not null)");
                t.HasCheckConstraint(
                    "ck_memberships_deactivated_at",
                    $"(status = '{MembershipStatus.Deactivated}') = (deactivated_at is not null)");
            });

            builder.HasOrgKey();

            builder.Property(x => x.Role).IsRequired();

            builder.Property(x => x.Status)
                .IsRequired()
                .HasDefaultValue(MembershipStatus.Active);

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            builder.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");

            builder.HasIndex(x => new { x.OrganizationId, x.UserId }).IsUnique();

            builder.HasIndex(x => x.TenantId)
                .IsUnique()
                .HasFilter("tenant_id is not null")
                .HasDatabaseName("ux_memberships_tenant");

            builder.HasOne<Organization>()
                .WithMany()
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.DeactivatedBy)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
