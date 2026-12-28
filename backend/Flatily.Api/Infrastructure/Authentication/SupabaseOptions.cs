namespace Flatily.Api.Infrastructure.Authentication
{
    // Values come from the "Supabase" section in appsettings.
    // On hosting set the env variable Supabase__Url.
    public class SupabaseOptions
    {
        public const string SectionName = "Supabase";

        // Project URL, e.g. https://<project>.supabase.co (not a secret).
        public string Url { get; set; } = string.Empty;

        // Supabase Auth puts this value into the "iss" claim of every token.
        public string Issuer => $"{Url.TrimEnd('/')}/auth/v1";
    }
}
