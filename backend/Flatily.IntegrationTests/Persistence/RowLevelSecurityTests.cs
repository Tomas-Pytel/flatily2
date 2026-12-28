using Flatily.Api.Infrastructure.Persistence;
using Flatily.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Flatily.IntegrationTests.Persistence
{
    public class RowLevelSecurityTests : IClassFixture<FlatilyApiFactory>
    {
        private readonly FlatilyApiFactory _factory;

        public RowLevelSecurityTests(FlatilyApiFactory factory)
        {
            _factory = factory;
        }

        // Fails when any table in public has RLS off.
        // Reminder: a migration that adds a table must also enable RLS on it.
        [Fact]
        public async Task AllPublicTables_HaveRowLevelSecurityEnabled()
        {
            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var tablesWithoutRls = await dbContext.Database
                .SqlQueryRaw<string>(
                    """
                    select c.relname as "Value"
                    from pg_class c
                    join pg_namespace n on n.oid = c.relnamespace
                    where n.nspname = 'public' and c.relkind in ('r', 'p') and not c.relrowsecurity
                    """)
                .ToListAsync(TestContext.Current.CancellationToken);

            Assert.Empty(tablesWithoutRls);
        }
    }
}
