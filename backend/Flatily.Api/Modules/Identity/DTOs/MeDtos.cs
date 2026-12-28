namespace Flatily.Api.Modules.Identity.DTOs
{
    public record MeDto(
        Guid Id,
        string Email,
        string? FullName
    );
}
