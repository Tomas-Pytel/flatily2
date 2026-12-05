using Flatily.Api.Infrastructure.Persistence;
using Flatily.Api.Modules.Identity.Models;
using Flatily.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Flatily.IntegrationTests.Persistence
{
    public class TimestampsInterceptorTests : IClassFixture<FlatilyApiFactory>
    {
        private readonly FlatilyApiFactory _factory;

        public TimestampsInterceptorTests(FlatilyApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Insert_SetsCreatedAtAndUpdatedAtToSameTime()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            User user = new User(Guid.NewGuid(), "insert@example.com");

            await _factory.SeedAsync(user);

            User saved = await LoadUserAsync(user.Id, cancellationToken);

            Assert.NotEqual(default, saved.CreatedAt);
            Assert.Equal(saved.CreatedAt, saved.UpdatedAt);
        }

        [Fact]
        public async Task Update_MovesUpdatedAtAndKeepsCreatedAt()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            User user = new User(Guid.NewGuid(), "before@example.com");
            await _factory.SeedAsync(user);
            User before = await LoadUserAsync(user.Id, cancellationToken);

            using (IServiceScope scope = _factory.Services.CreateScope())
            {
                AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                User tracked = await dbContext.Users.SingleAsync(u => u.Id == user.Id, cancellationToken);

                tracked.Email = "after@example.com";
                // A service must not be able to rewrite created_at.
                tracked.CreatedAt = DateTimeOffset.UnixEpoch;

                await dbContext.SaveChangesAsync(cancellationToken);
            }

            User after = await LoadUserAsync(user.Id, cancellationToken);

            Assert.Equal("after@example.com", after.Email);
            Assert.Equal(before.CreatedAt, after.CreatedAt);
            Assert.True(after.UpdatedAt > before.UpdatedAt);
        }

        private async Task<User> LoadUserAsync(Guid id, CancellationToken cancellationToken)
        {
            using IServiceScope scope = _factory.Services.CreateScope();
            AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            return await dbContext.Users.AsNoTracking().SingleAsync(u => u.Id == id, cancellationToken);
        }
    }
}
