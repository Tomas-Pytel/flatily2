namespace Flatily.Api.Common.Entities
{
    public interface IOrganizationEntity
    {
        Guid Id { get; }
        Guid OrganizationId { get; set; }
    }
}
