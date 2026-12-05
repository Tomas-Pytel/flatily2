using Ardalis.Result;
using Flatily.Api.Common.Authorization;
using Flatily.Api.Common.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Flatily.IntegrationTests.Infrastructure
{
    // Exists only in tests (added in FlatilyApiFactory). Lets tests go through the whole HTTP pipeline
    // with a real policy or a real Result mapping before the API has such endpoints.
    [Route("api/v1/test-endpoints")]
    [ApiController]
    public class TestEndpointsController : ControllerBase
    {
        public const string AdminOnlyPath = "/api/v1/test-endpoints/admin-only";
        public const string NotFoundPath = "/api/v1/test-endpoints/not-found";
        public const string InvalidPath = "/api/v1/test-endpoints/invalid";
        public const string ThrowsPath = "/api/v1/test-endpoints/throws";
        public const string NotFoundMessage = "Testovací záznam neexistuje.";

        [Authorize(Policy = Policies.Admin)]
        [HttpGet("admin-only")]
        public ActionResult<string> AdminOnly()
        {
            return this.ToActionResult(Result<string>.Success("ok"));
        }

        [AllowAnonymous]
        [HttpGet("not-found")]
        public ActionResult<string> NotFoundResult()
        {
            return this.ToActionResult(Result<string>.NotFound(NotFoundMessage));
        }

        [AllowAnonymous]
        [HttpGet("invalid")]
        public ActionResult<string> InvalidResult()
        {
            Result<string> result = Result<string>.Invalid(new ValidationError
            {
                Identifier = "name",
                ErrorMessage = "Názov je povinný.",
            });

            return this.ToActionResult(result);
        }

        // An unexpected exception: UseExceptionHandler must turn it into 500 ProblemDetails.
        [AllowAnonymous]
        [HttpGet("throws")]
        public ActionResult<string> Throws()
        {
            throw new InvalidOperationException("Test exception.");
        }
    }
}
