using Flatily.Api.Common.Authorization;
using Flatily.Api.Common.Entities;
using Flatily.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Flatily.UnitTests.Infrastructure.Persistence
{
    public class AppDbContextTests
    {
        // The organization filter is written by hand for each entity in AppDbContext.
        // This test catches a new business entity without it (a data leak between organizations).
        [Fact]
        public void EveryOrganizationEntity_HasQueryFilter()
        {
            DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql("Host=localhost")
                .Options;

            using AppDbContext dbContext = new AppDbContext(options, new CurrentUser());

            List<string> entitiesWithoutFilter = dbContext.Model.GetEntityTypes()
                .Where(e => typeof(IOrganizationEntity).IsAssignableFrom(e.ClrType))
                .Where(e => e.GetDeclaredQueryFilters().Count == 0)
                .Select(e => e.ClrType.Name)
                .ToList();

            Assert.Empty(entitiesWithoutFilter);
        }
    }
}
