namespace Flatily.Api.Common.Responses
{
    // Slovak titles for ProblemDetails, one per status code (chapter 7.4).
    // The title is the same for every error with this status, the detail says what exactly happened.
    public static class ProblemTitles
    {
        public const string BadRequest = "Zadané údaje nie sú platné.";
        public const string Unauthorized = "Nie ste prihlásený.";
        public const string Forbidden = "Na túto akciu nemáte oprávnenie.";
        public const string NotFound = "Záznam sa nenašiel.";
        public const string Conflict = "Zmena je v konflikte s aktuálnymi údajmi.";
        public const string UnprocessableEntity = "Požiadavku nie je možné spracovať.";
        public const string TooManyRequests = "Príliš veľa požiadaviek. Skúste to znova o chvíľu.";
        public const string InternalServerError = "Nastala neočakávaná chyba.";
        public const string ServiceUnavailable = "Služba je dočasne nedostupná.";

        public static string For(int statusCode)
        {
            return statusCode switch
            {
                StatusCodes.Status400BadRequest => BadRequest,
                StatusCodes.Status401Unauthorized => Unauthorized,
                StatusCodes.Status403Forbidden => Forbidden,
                StatusCodes.Status404NotFound => NotFound,
                StatusCodes.Status409Conflict => Conflict,
                StatusCodes.Status422UnprocessableEntity => UnprocessableEntity,
                StatusCodes.Status429TooManyRequests => TooManyRequests,
                StatusCodes.Status503ServiceUnavailable => ServiceUnavailable,
                _ => InternalServerError,
            };
        }
    }
}
