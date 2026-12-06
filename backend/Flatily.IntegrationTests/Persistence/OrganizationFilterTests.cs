using Flatily.Api.Common.Authorization;
using Flatily.Api.Infrastructure.Persistence;
using Flatily.Api.Modules.Identity.Models;
using Flatily.Api.Modules.Organizations.Models;
using Flatily.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Flatily.IntegrationTests.Persistence
{
    // Organization isolation (chapter 7.3): the global filter and OrganizationId on save.
    // memberships is the only business table in M0, so the tests use it.
    public class OrganizationFilterTests : IClassFixture<FlatilyApiFactory>
    {
        private readonly FlatilyApiFactory _factory;

        public OrganizationFilterTests(FlatilyApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Query_ReturnsOnlyCurrentOrganizationRows()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Membership memberA = await SeedOrganizationWithMemberAsync();
            Membership memberB = await SeedOrganizationWithMemberAsync();

            using IServiceScope scope = CreateScopeFor(memberA);
            AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            List<Membership> memberships = await dbContext.Memberships.AsNoTracking().ToListAsync(cancellationToken);

            Assert.Contains(memberships, m => m.Id == memberA.Id);
            Assert.DoesNotContain(memberships, m => m.Id == memberB.Id);
            Assert.All(memberships, m => Assert.Equal(memberA.OrganizationId, m.OrganizationId));
        }

        // A service loading a row by id from another organization gets null, the API then returns 404.
        [Fact]
        public async Task FindById_FromOtherOrganization_ReturnsNull()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Membership memberA = await SeedOrganizationWithMemberAsync();
            Membership memberB = await SeedOrganizationWithMemberAsync();

            using IServiceScope scope = CreateScopeFor(memberA);
            AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            Membership? found = await dbContext.Memberships
                .AsNoTracking()
                .SingleOrDefaultAsync(m => m.Id == memberB.Id, cancellationToken);

            Assert.Null(found);
        }

        [Fact]
        public async Task Query_WithoutOrganization_ReturnsNothing()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Membership member = await SeedOrganizationWithMemberAsync();

            using IServiceScope scope = _factory.Services.CreateScope();
            AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            bool exists = await dbContext.Memberships.AnyAsync(m => m.Id == member.Id, cancellationToken);

            Assert.False(exists);
        }

        [Fact]
        public async Task Save_WithoutOrganizationId_UsesCurrentOrganization()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Membership memberA = await SeedOrganizationWithMemberAsync();
            User newUser = new User(Guid.NewGuid(), $"{Guid.NewGuid()}@test.sk");
            await _factory.SeedAsync(newUser);

            Membership added = new Membership { UserId = newUser.Id, Role = MembershipRole.Manager };

            using (IServiceScope scope = CreateScopeFor(memberA))
            {
                AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                dbContext.Memberships.Add(added);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            using (IServiceScope scope = CreateScopeFor(memberA))
            {
                AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                Membership saved = await dbContext.Memberships.AsNoTracking().SingleAsync(m => m.Id == added.Id, cancellationToken);

                Assert.Equal(memberA.OrganizationId, saved.OrganizationId);
            }
        }

        [Fact]
        public async Task Save_WithoutCurrentOrganization_Throws()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            User newUser = new User(Guid.NewGuid(), $"{Guid.NewGuid()}@test.sk");
            await _factory.SeedAsync(newUser);

            using IServiceScope scope = _factory.Services.CreateScope();
            AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.Memberships.Add(new Membership { UserId = newUser.Id, Role = MembershipRole.Manager });

            await Assert.ThrowsAsync<InvalidOperationException>(() => dbContext.SaveChangesAsync(cancellationToken));
        }

        [Fact]
        public async Task Save_IntoOtherOrganization_Throws()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Membership memberA = await SeedOrganizationWithMemberAsync();
            Membership memberB = await SeedOrganizationWithMemberAsync();
            User newUser = new User(Guid.NewGuid(), $"{Guid.NewGuid()}@test.sk");
            await _factory.SeedAsync(newUser);

            using IServiceScope scope = CreateScopeFor(memberA);
            AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.Memberships.Add(new Membership
            {
                OrganizationId = memberB.OrganizationId,
                UserId = newUser.Id,
                Role = MembershipRole.Manager,
            });

            await Assert.ThrowsAsync<InvalidOperationException>(() => dbContext.SaveChangesAsync(cancellationToken));
        }

        [Fact]
        public async Task Update_OrganizationId_IsNotSaved()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Membership memberA = await SeedOrganizationWithMemberAsync();
            Membership memberB = await SeedOrganizationWithMemberAsync();

            using (IServiceScope scope = CreateScopeFor(memberA))
            {
                AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                Membership tracked = await dbContext.Memberships.SingleAsync(m => m.Id == memberA.Id, cancellationToken);

                tracked.OrganizationId = memberB.OrganizationId;
                tracked.Role = MembershipRole.Manager;

                await dbContext.SaveChangesAsync(cancellationToken);
            }

            using (IServiceScope scope = CreateScopeFor(memberA))
            {
                AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                Membership saved = await dbContext.Memberships.AsNoTracking().SingleAsync(m => m.Id == memberA.Id, cancellationToken);

                // The other change is saved, only the organization stays.
                Assert.Equal(memberA.OrganizationId, saved.OrganizationId);
                Assert.Equal(MembershipRole.Manager, saved.Role);
            }
        }

        // Same as the middleware does for a real request.
        private IServiceScope CreateScopeFor(Membership membership)
        {
            IServiceScope scope = _factory.Services.CreateScope();
            CurrentUser currentUser = scope.ServiceProvider.GetRequiredService<CurrentUser>();
            currentUser.SetUser(membership.UserId, false);
            currentUser.SetMembership(membership.Id, membership.OrganizationId, membership.Role, membership.TenantId);
            return scope;
        }

        private async Task<Membership> SeedOrganizationWithMemberAsync()
        {
            User user = new User(Guid.NewGuid(), $"{Guid.NewGuid()}@test.sk");
            Organization organization = new Organization { Name = "Test" };
            Membership membership = new Membership
            {
                OrganizationId = organization.Id,
                UserId = user.Id,
                Role = MembershipRole.Admin,
            };

            await _factory.SeedAsync(user, organization, membership);
            return membership;
        }
    }
}
