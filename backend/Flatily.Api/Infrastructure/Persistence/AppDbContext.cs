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
                else if (entry.State == EntityState.Added
                    && CurrentOrganizationId is not null
                    && entry.Entity.OrganizationId != CurrentOrganizationId)
                {
                    // A bug in a service (e.g. OrganizationId taken from the request) must not write into another organization.
                    // Without a current organization (seed, organization registration) an explicit value is allowed.
                    throw new InvalidOperationException("Cannot save data into another organization.");
                }
                else if (entry.State == EntityState.Modified)
                {
                    // A row never moves to another organization.
                    // Entities with HasOrgKey never get here: EF throws earlier, OrganizationId is part of a key.
                    // This covers entities without the org key.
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

            // Organization filter: one line for every entity with IOrganizationEntity.
            // No organization (anonymous or no membership): the filter matches nothing.
            // Bypass only with IgnoreQueryFilters and a comment why it is safe.
            // AppDbContextTests fails when a new business entity is missing here.
            modelBuilder.Entity<Membership>().HasQueryFilter(m => m.OrganizationId == CurrentOrganizationId);
        }
    }
}
