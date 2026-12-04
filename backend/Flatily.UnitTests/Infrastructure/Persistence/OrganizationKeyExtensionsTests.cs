using Flatily.Api.Common.Entities;
using Flatily.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Flatily.UnitTests.Infrastructure.Persistence
{
    // The model is built in memory only; the connection string is never opened.
    public class OrganizationKeyExtensionsTests
    {
        [Fact]
        public void HasOrgForeignKey_CreatesCompositeForeignKeyToOrgKey()
        {
            var fk = GetForeignKey<TestModelContext>(typeof(Room), nameof(Room.BuildingId));

            Assert.Equal(
                new[] { "organization_id", "building_id" },
                fk.Properties.Select(p => p.GetColumnName()));
            Assert.Equal(
                new[] { nameof(IOrganizationEntity.OrganizationId), nameof(IOrganizationEntity.Id) },
                fk.PrincipalKey.Properties.Select(p => p.Name));
            Assert.False(fk.PrincipalKey.IsPrimaryKey());
            Assert.Equal(typeof(Building), fk.PrincipalEntityType.ClrType);
        }

        [Fact]
        public void HasOrgForeignKey_DefaultsToRestrict()
        {
            var fk = GetForeignKey<TestModelContext>(typeof(Room), nameof(Room.BuildingId));

            Assert.Equal(DeleteBehavior.Restrict, fk.DeleteBehavior);
        }

        [Fact]
        public void HasOrgForeignKey_NullableReference_IsOptionalAndKeepsOrganizationId()
        {
            var fk = GetForeignKey<TestModelContext>(typeof(Room), nameof(Room.ParentRoomId));

            Assert.False(fk.IsRequired);
            Assert.Equal(
                new[] { nameof(IOrganizationEntity.OrganizationId), nameof(Room.ParentRoomId) },
                fk.Properties.Select(p => p.Name));
            Assert.False(fk.Properties[0].IsNullable);
        }

        [Fact]
        public void HasOrgForeignKey_PassesCustomDeleteBehavior()
        {
            var fk = GetForeignKey<TestModelContext>(typeof(RoomLine), nameof(RoomLine.RoomId));

            Assert.Equal(DeleteBehavior.Cascade, fk.DeleteBehavior);
        }

        [Fact]
        public void HasOrgKey_AddsUniqueOrgKeyWithoutIncomingReference()
        {
            var entity = GetModel<TestModelContext>().FindEntityType(typeof(RoomLine))!;

            var key = Assert.Single(entity.GetKeys(), k => !k.IsPrimaryKey());
            Assert.Equal(
                new[] { "organization_id", "id" },
                key.Properties.Select(p => p.GetColumnName()));
        }

        [Fact]
        public void HasOrgForeignKey_RejectsExpressionThatIsNotProperty()
        {
            Assert.Throws<ArgumentException>(() => GetModel<InvalidExpressionContext>());
        }

        private static IForeignKey GetForeignKey<TContext>(Type dependent, string foreignKeyProperty)
            where TContext : DbContext
        {
            return GetModel<TContext>()
                .FindEntityType(dependent)!
                .GetForeignKeys()
                .Single(fk => fk.Properties.Any(p => p.Name == foreignKeyProperty));
        }

        private static IModel GetModel<TContext>()
            where TContext : DbContext
        {
            var options = new DbContextOptionsBuilder<TContext>()
                .UseNpgsql("Host=localhost")
                .UseSnakeCaseNamingConvention()
                .Options;

            using var context = (TContext)Activator.CreateInstance(typeof(TContext), options)!;
            return context.GetService<IDesignTimeModel>().Model;
        }

        private sealed class Building : Entity, IOrganizationEntity
        {
            public Guid OrganizationId { get; set; }
        }

        private sealed class Room : Entity, IOrganizationEntity
        {
            public Guid OrganizationId { get; set; }
            public Guid BuildingId { get; set; }
            public Building? Building { get; set; }
            public Guid? ParentRoomId { get; set; }
        }

        private sealed class RoomLine : Entity, IOrganizationEntity
        {
            public Guid OrganizationId { get; set; }
            public Guid RoomId { get; set; }
        }

        private sealed class TestModelContext(DbContextOptions<TestModelContext> options) : DbContext(options)
        {
            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Building>(b => b.HasOrgKey());

                modelBuilder.Entity<Room>(b =>
                {
                    b.HasOrgKey();
                    b.HasOne(r => r.Building).WithMany().HasOrgForeignKey(r => r.BuildingId);
                    b.HasOne<Room>().WithMany().HasOrgForeignKey(r => r.ParentRoomId);
                });

                modelBuilder.Entity<RoomLine>(b =>
                {
                    b.HasOrgKey();
                    b.HasOne<Room>().WithMany().HasOrgForeignKey(l => l.RoomId, DeleteBehavior.Cascade);
                });
            }
        }

        private sealed class InvalidExpressionContext(DbContextOptions<InvalidExpressionContext> options)
            : DbContext(options)
        {
            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Building>(b => b.HasOrgKey());
                modelBuilder.Entity<Room>(b =>
                {
                    b.HasOrgKey();
                    b.HasOne(r => r.Building).WithMany().HasOrgForeignKey(r => Guid.Empty);
                });
            }
        }
    }
}
