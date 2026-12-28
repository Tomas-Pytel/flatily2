using Ardalis.Result;
using Flatily.Api.Infrastructure.Persistence;
using Flatily.Api.Modules.Identity.DTOs;
using Flatily.Api.Modules.Identity.Models;
using Flatily.Api.Modules.Identity.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Flatily.Api.Modules.Identity.Services
{
    public class MeService : IMeService
    {
        private readonly AppDbContext _dbContext;

        public MeService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<MeDto>> GetAsync(Guid userId, string email, CancellationToken cancellationToken)
        {
            // Creates the user on the first call. Later it only updates the email if it changed in Supabase.
            // One SQL statement, so two parallel calls never create a second row.
            await _dbContext.Database.ExecuteSqlInterpolatedAsync(
                $"""
                insert into users (id, email) values ({userId}, {email})
                on conflict (id) do update set email = excluded.email, updated_at = now()
                where users.email <> excluded.email
                """,
                cancellationToken);

            User user = await _dbContext.Users
                .AsNoTracking()
                .SingleAsync(u => u.Id == userId, cancellationToken);

            MeDto me = new MeDto(user.Id, user.Email, user.FullName);
            return Result<MeDto>.Success(me);
        }
    }
}
