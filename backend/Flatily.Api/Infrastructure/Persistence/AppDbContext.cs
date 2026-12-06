using System.Reflection;
using Flatily.Api.Common.Authorization;
using Flatily.Api.Common.Entities;
using Flatily.Api.Modules.Identity.Models;
using Flatily.Api.Modules.Organizations.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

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

        // SaveChanges() and SaveChangesAsync() without arguments also end up in these two.
        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            SetOrganizationId();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            SetOrganizationId();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        // Services never set OrganizationId by hand, it always comes from the current request.
        private void SetOrganizationId()
        {
            foreach (EntityEntry<IOrganizationEntity> entry in ChangeTracker.Entries<IOrganizationEntity>())
            {
                if (entry.State == EntityState.Added && entry.Entity.OrganizationId == Guid.Empty)
                {
                    entry.Entity.OrganizationId = CurrentOrganizationId
                        ?? throw new InvalidOperationException("Cannot save organization data without a current organization.");
                }
                else if (entry.State == EntityState.Modified)
                {
                    // A row never moves to another organization.
                    entry.Property(e => e.OrganizationId).IsModified = false;
                }
            }
        }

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
