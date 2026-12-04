namespace Flatily.Api.Common.Entities
{
    public abstract class Entity
    {
        public Guid Id { get; init; } = Guid.CreateVersion7();

        public uint Version { get; private set; }
    }
}
