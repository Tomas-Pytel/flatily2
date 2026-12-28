using Ardalis.Result;
using Flatily.Api.Modules.Identity.DTOs;

namespace Flatily.Api.Modules.Identity.Services.Interfaces
{
    public interface IMeService
    {
        public Task<Result<MeDto>> GetAsync(Guid userId, string email, CancellationToken cancellationToken);
    }
}
