using System.Reflection;
using Flatily.Api.Common.Authorization;
using Flatily.Api.Common.Entities;
using Flatily.Api.Modules.Identity.Models;
using Flatily.Api.Modules.Organizations.Models;
using Microsoft.EntityFrameworkCore;

namespace Flatily.Api.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        private static readonly MethodInfo ApplyOrganizationFilterMethod = typeof(AppDbContext)
            .GetMethod(nameof(ApplyOrganizationFilter), BindingFlags.Instance | BindingFlags.NonPublic)!;

        private readonly ICurrentOrganization _currentOrganization;

        public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentOrganization currentOrganization) : base(options)
        {
            _currentOrganization = currentOrganization;
        }

        public DbSet<Organization> Organizations => Set<Organization>();

        public DbSet<User> Users => Set<User>();

        public DbSet<Membership> Memberships => Set<Membership>();

        // Read on every query, not when the context is created: the middleware sets the organization later.
        private Guid? CurrentOrganizationId => _currentOrganization.OrganizationId;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                .Where(e => typeof(Entity).IsAssignableFrom(e.ClrType)))
            {
                modelBuilder.Entity(entityType.ClrType)
                    .Property(nameof(Entity.Version))
                    .HasColumnName("xmin")
                    .HasColumnType("xid")
                    .IsRowVersion();
            }

            // Every business table gets the organization filter automatically, nothing to add per entity.
            foreach (Type clrType in modelBuilder.Model.GetEntityTypes()
                .Select(e => e.ClrType)
                .Where(t => typeof(IOrganizationEntity).IsAssignableFrom(t))
                .ToList())
            {
                ApplyOrganizationFilterMethod.MakeGenericMethod(clrType).Invoke(this, [modelBuilder]);
            }
        }

        // No organization (anonymous or no membership): the filter matches nothing.
        // Bypass only with IgnoreQueryFilters and a comment why it is safe.
        private void ApplyOrganizationFilter<TEntity>(ModelBuilder modelBuilder)
            where TEntity : class, IOrganizationEntity
        {
            modelBuilder.Entity<TEntity>()
                .HasQueryFilter(e => e.OrganizationId == CurrentOrganizationId);
        }
    }
}
