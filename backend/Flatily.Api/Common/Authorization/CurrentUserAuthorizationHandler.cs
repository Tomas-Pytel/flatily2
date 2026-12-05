using Microsoft.AspNetCore.Authorization;

namespace Flatily.Api.Common.Authorization
{
    // Checks roles from CurrentUser (memberships table), never from the token.
    // Scoped, because CurrentUser is scoped (one per request).
    public class CurrentUserAuthorizationHandler : IAuthorizationHandler
    {
        private readonly CurrentUser _currentUser;

        public CurrentUserAuthorizationHandler(CurrentUser currentUser)
        {
            _currentUser = currentUser;
        }

        public Task HandleAsync(AuthorizationHandlerContext context)
        {
            foreach (var requirement in context.PendingRequirements.ToList())
            {
                var isMet = requirement switch
                {
                    MembershipRoleRequirement role =>
                        _currentUser.Role is not null && role.AllowedRoles.Contains(_currentUser.Role),
                    SuperAdminRequirement => _currentUser.IsSuperAdmin,
                    _ => false,
                };

                // Not calling Fail: other handlers may still decide. No Succeed = 403.
                if (isMet)
                {
                    context.Succeed(requirement);
                }
            }

            return Task.CompletedTask;
        }
    }
}
