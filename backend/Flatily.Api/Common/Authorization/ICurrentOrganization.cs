namespace Flatily.Api.Common.Authorization
{
    // The organization of the current request. AppDbContext filters every query by it.
    // Null: anonymous request or a user without a membership, who must see no business data.
    public interface ICurrentOrganization
    {
        Guid? OrganizationId { get; }
    }
}
