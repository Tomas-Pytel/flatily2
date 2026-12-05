using Microsoft.AspNetCore.Authorization;

namespace Flatily.Api.Common.Authorization
{
    // Met when users.platform_role is super_admin.
    public class SuperAdminRequirement : IAuthorizationRequirement
    {
    }
}
