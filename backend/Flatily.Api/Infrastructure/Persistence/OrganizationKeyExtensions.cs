using System.Linq.Expressions;
using Flatily.Api.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Flatily.Api.Infrastructure.Persistence
{
    public static class OrganizationKeyExtensions
    {
        private static readonly string[] OrgKeyProperties =
        [
            nameof(IOrganizationEntity.OrganizationId),
            nameof(IOrganizationEntity.Id),
        ];

        public static KeyBuilder HasOrgKey<TEntity>(this EntityTypeBuilder<TEntity> builder)
            where TEntity : class, IOrganizationEntity
        {
            return builder.HasAlternateKey(OrgKeyProperties);
        }

        public static ReferenceCollectionBuilder<TPrincipal, TDependent> HasOrgForeignKey<TPrincipal, TDependent>(
            this ReferenceCollectionBuilder<TPrincipal, TDependent> relationship,
            Expression<Func<TDependent, Guid?>> foreignKey,
            DeleteBehavior onDelete = DeleteBehavior.Restrict)
            where TPrincipal : class, IOrganizationEntity
            where TDependent : class, IOrganizationEntity
        {
            return relationship
                .HasForeignKey(nameof(IOrganizationEntity.OrganizationId), GetPropertyName(foreignKey))
                .HasPrincipalKey(OrgKeyProperties)
                .OnDelete(onDelete);
        }

        private static string GetPropertyName<TDependent>(Expression<Func<TDependent, Guid?>> expression)
        {
            // x => x.BuildingId with a non-nullable Guid becomes Convert(x.BuildingId, Guid?).
            // Unwrap the Convert to get the property itself.
            var body = expression.Body is UnaryExpression { NodeType: ExpressionType.Convert } convert
                ? convert.Operand
                : expression.Body;

            if (body is MemberExpression { Expression: ParameterExpression } member)
            {
                return member.Member.Name;
            }

            throw new ArgumentException(
                $"Expression '{expression}' must be a simple property access, e.g. x => x.PropertyId.",
                nameof(expression));
        }
    }
}
