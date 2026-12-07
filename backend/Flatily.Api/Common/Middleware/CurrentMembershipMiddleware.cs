using Flatily.Api.Common.Authorization;
using Flatily.Api.Common.Responses;
using Flatily.Api.Infrastructure.Persistence;
using Flatily.Api.Modules.Identity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Flatily.Api.Common.Middleware
{
    // Runs on every request with a valid token and finds the current organization and role.
    // Reads the database on every call, so a role change or deactivation applies at once.
    public class CurrentMembershipMiddleware
    {
        private readonly RequestDelegate _next;

        public CurrentMembershipMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context,
            CurrentUser currentUser,
            IProblemDetailsService problemDetailsService)
        {
            // No token or invalid token: anonymous request.
            // Endpoints that need a user return 401 later (authorization).
            if (context.User.Identity?.IsAuthenticated != true)
            {
                await _next(context);
                return;
            }

            // Supabase puts the user id (= users.id) into "sub".
            if (!Guid.TryParse(context.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var userId))
            {
                await WriteProblemAsync(
                    context,
                    problemDetailsService,
                    StatusCodes.Status401Unauthorized,
                    "Neplatný prihlasovací token.");
                return;
            }

            // Resolved only here, so anonymous requests (e.g. /health/live) never create a DbContext
            // and do not depend on the database configuration.
            AppDbContext dbContext = context.RequestServices.GetRequiredService<AppDbContext>();

            // The users row may not exist yet (created by the first /me call).
            var platformRole = await dbContext.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => u.PlatformRole)
                .FirstOrDefaultAsync(context.RequestAborted);

            currentUser.SetUser(userId, platformRole == PlatformRole.SuperAdmin);

            // The organization is not known yet, so the global organization filter must be off here.
            // Safe: the query is limited to the caller's own memberships.
            var memberships = await dbContext.Memberships
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(m => m.UserId == userId)
                .OrderBy(m => m.CreatedAt)
                .ThenBy(m => m.Id)
                .Select(m => new { m.Id, m.OrganizationId, m.Role, m.Status, m.TenantId })
                .ToListAsync(context.RequestAborted);

            // Until there is an organization switch (ADM-13), use the oldest active membership.
            var active = memberships.FirstOrDefault(m => m.Status == MembershipStatus.Active);

            // Has memberships, but all are deactivated: no access even with a valid token.
            if (active is null && memberships.Count > 0)
            {
                await WriteProblemAsync(
                    context,
                    problemDetailsService,
                    StatusCodes.Status403Forbidden,
                    "Váš prístup bol deaktivovaný.");
                return;
            }

            // No membership at all (e.g. just signed up) is allowed: /me must work.
            if (active is not null)
            {
                currentUser.SetMembership(active.Id, active.OrganizationId, active.Role, active.TenantId);
            }

            await _next(context);
        }

        private static async Task WriteProblemAsync(
            HttpContext context,
            IProblemDetailsService problemDetailsService,
            int statusCode,
            string detail)
        {
            context.Response.StatusCode = statusCode;

            await problemDetailsService.WriteAsync(new ProblemDetailsContext
            {
                HttpContext = context,
                ProblemDetails = new ProblemDetails
                {
                    Status = statusCode,
                    Title = ProblemTitles.For(statusCode),
                    Detail = detail,
                },
            });
        }
    }
}
