using Ardalis.Result;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Flatily.Api.Common.Responses
{
    // Turns an Ardalis Result from a service into an HTTP response.
    // Errors become ProblemDetails: the title is Slovak and fixed per status, the detail is the message from the Result.
    public static class ResultExtensions
    {
        public static ActionResult<T> ToActionResult<T>(this ControllerBase controller, Result<T> result)
        {
            ActionResult actionResult = result.Status switch
            {
                ResultStatus.Ok => controller.Ok(result.Value),
                ResultStatus.Created => controller.StatusCode(StatusCodes.Status201Created, result.Value),
                ResultStatus.NoContent => controller.NoContent(),
                ResultStatus.Invalid => ToValidationProblem(controller, result.ValidationErrors),
                _ => ToProblem(controller, result.Status, result.Errors),
            };

            return actionResult;
        }

        public static ActionResult ToActionResult(this ControllerBase controller, Result result)
        {
            return result.Status switch
            {
                ResultStatus.Ok => controller.Ok(),
                ResultStatus.NoContent => controller.NoContent(),
                ResultStatus.Invalid => ToValidationProblem(controller, result.ValidationErrors),
                _ => ToProblem(controller, result.Status, result.Errors),
            };
        }

        private static ActionResult ToProblem(ControllerBase controller, ResultStatus status, IEnumerable<string> errors)
        {
            (int statusCode, string title) = status switch
            {
                ResultStatus.NotFound => (StatusCodes.Status404NotFound, "Záznam sa nenašiel."),
                ResultStatus.Conflict => (StatusCodes.Status409Conflict, "Zmena je v konflikte s aktuálnymi údajmi."),
                ResultStatus.Forbidden => (StatusCodes.Status403Forbidden, "Na túto akciu nemáte oprávnenie."),
                ResultStatus.Unauthorized => (StatusCodes.Status401Unauthorized, "Nie ste prihlásený."),
                ResultStatus.Unavailable => (StatusCodes.Status503ServiceUnavailable, "Služba je dočasne nedostupná."),
                ResultStatus.Error => (StatusCodes.Status422UnprocessableEntity, "Požiadavku nie je možné spracovať."),
                _ => (StatusCodes.Status500InternalServerError, "Nastala neočakávaná chyba."),
            };

            string? detail = errors.Any() ? string.Join(" ", errors) : null;

            return controller.Problem(detail: detail, statusCode: statusCode, title: title);
        }

        // 400 with the errors per field, so the web can show them next to the inputs.
        private static ActionResult ToValidationProblem(ControllerBase controller, IEnumerable<ValidationError> errors)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();

            foreach (ValidationError error in errors)
            {
                modelState.AddModelError(error.Identifier ?? string.Empty, error.ErrorMessage);
            }

            return controller.ValidationProblem(
                title: "Zadané údaje nie sú platné.",
                modelStateDictionary: modelState);
        }
    }
}
