using Ardalis.Result;
using Flatily.Api.Common.Authorization;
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
        private readonly CurrentUser _currentUser;

        public MeService(AppDbContext dbContext, CurrentUser currentUser)
        {
            _dbContext = dbContext;
            _currentUser = currentUser;
        }

        public async Task<Result<MeDto>> GetAsync(string email, CancellationToken cancellationToken)
        {
            // [Authorize] on the controller makes sure this never happens. A bug if it does, so 500.
            Guid userId = _currentUser.UserId
                ?? throw new InvalidOperationException("/me requires a signed-in user.");

            // Idempotent: a retry after a network error or two parallel calls never create a second row.
            // created_at and updated_at come from the column defaults, the interceptor does not see raw SQL.
            await _dbContext.Database.ExecuteSqlInterpolatedAsync(
                $"insert into users (id, email) values ({userId}, {email}) on conflict (id) do nothing",
                cancellationToken);

            User user = await _dbContext.Users.SingleAsync(u => u.Id == userId, cancellationToken);

            // Email is a copy from Supabase (chapter 6). Updated through EF, so the interceptor sets updated_at.
            if (user.Email != email)
            {
                user.Email = email;

                try
                {
                    await _dbContext.SaveChangesAsync(cancellationToken);
                }
                catch (DbUpdateConcurrencyException)
                {
                    // A parallel /me changed the row first. It wrote the same email from Supabase.
                }
            }

            MeMembershipDto? membership = null;

            if (_currentUser.HasMembership)
            {
                Guid organizationId = _currentUser.OrganizationId!.Value;

                string organizationName = await _dbContext.Organizations
                    .AsNoTracking()
                    .Where(o => o.Id == organizationId)
                    .Select(o => o.Name)
                    .SingleAsync(cancellationToken);

                membership = new MeMembershipDto(
                    organizationId,
                    organizationName,
                    _currentUser.Role!,
                    _currentUser.TenantId);
            }

            MeDto me = new MeDto(user.Id, user.Email, user.FullName, _currentUser.IsSuperAdmin, membership);
            return Result<MeDto>.Success(me);
        }
    }
}
