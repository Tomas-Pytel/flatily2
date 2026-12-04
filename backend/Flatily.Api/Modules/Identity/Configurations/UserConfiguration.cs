using Flatily.Api.Modules.Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Flatily.Api.Modules.Identity.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users", t =>
            {
                t.HasCheckConstraint(
                    "ck_users_platform_role",
                    $"platform_role in ('{PlatformRole.SuperAdmin}')");
            });

            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.Email).IsRequired();

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            builder.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");
        }
    }
}
