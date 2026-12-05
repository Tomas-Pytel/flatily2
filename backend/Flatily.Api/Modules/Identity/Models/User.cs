using Flatily.Api.Common.Entities;

namespace Flatily.Api.Modules.Identity.Models
{
    public class User : Entity, IHasTimestamps
    {
        public User(Guid id, string email)
        {
            Id = id;
            Email = email;
        }

        public string Email { get; set; }

        public string? FullName { get; set; }

        public string? PlatformRole { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset UpdatedAt { get; set; }
    }
}
