using Ardalis.Result;
using Flatily.Api.Common.Responses;
using Flatily.Api.Modules.Identity.DTOs;
using Flatily.Api.Modules.Identity.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Flatily.Api.Modules.Identity.Controllers
{
    [Authorize]
    [Route("api/v1/me")]
    [ApiController]
    public class MeController : ControllerBase
    {
        // Supabase puts the email of the signed-in user into this claim.
        private const string EmailClaim = "email";

        private readonly IMeService _meService;

        public MeController(IMeService meService)
        {
            _meService = meService;
        }

        // Works without a membership: the web calls it right after sign-in.
        [HttpGet]
        [ProducesResponseType<MeDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
        public async Task<ActionResult<MeDto>> Get(CancellationToken cancellationToken)
        {
            string? email = User.FindFirst(EmailClaim)?.Value;

            if (string.IsNullOrWhiteSpace(email))
            {
                return Problem(
                    detail: "Prihlasovací token neobsahuje e-mail.",
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: ProblemTitles.Unauthorized);
            }

            Result<MeDto> result = await _meService.GetAsync(email, cancellationToken);
            return this.ToActionResult(result);
        }
    }
}
