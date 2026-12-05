namespace Flatily.Api.Common.Entities
{
    // Entities with created_at and updated_at. TimestampsInterceptor fills them on save.
    public interface IHasTimestamps
    {
        DateTimeOffset CreatedAt { get; set; }

        DateTimeOffset UpdatedAt { get; set; }
    }
}
