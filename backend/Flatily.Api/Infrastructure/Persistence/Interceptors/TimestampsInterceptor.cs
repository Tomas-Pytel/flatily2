using Flatily.Api.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Flatily.Api.Infrastructure.Persistence.Interceptors
{
    // Sets created_at and updated_at on every SaveChanges, so services never set them by hand.
    // Does not apply to raw SQL and ExecuteUpdate: there updated_at must be set in the query.
    public class TimestampsInterceptor : SaveChangesInterceptor
    {
        private readonly TimeProvider _timeProvider;

        public TimestampsInterceptor(TimeProvider timeProvider)
        {
            _timeProvider = timeProvider;
        }

        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            SetTimestamps(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            SetTimestamps(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void SetTimestamps(DbContext? context)
        {
            if (context is null)
            {
                return;
            }

            DateTimeOffset now = _timeProvider.GetUtcNow();

            foreach (EntityEntry<IHasTimestamps> entry in context.ChangeTracker.Entries<IHasTimestamps>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = now;

                    // created_at never changes after insert, even if a service set it by mistake.
                    entry.Property(e => e.CreatedAt).IsModified = false;
                }
            }
        }
    }
}
