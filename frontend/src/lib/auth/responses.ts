import type { ProblemDetails } from "@/lib/api/types";

// Returned by login and refresh. The refresh token is never in the body, only in the cookie.
export interface AccessTokenResponse {
  accessToken: string;
  // Seconds until the access token expires.
  expiresIn: number;
}

// Same titles as ProblemTitles.cs in the API.
const titles = {
  400: "Zadané údaje nie sú platné.",
  401: "Nie ste prihlásený.",
  429: "Príliš veľa požiadaviek. Skúste to znova o chvíľu.",
  503: "Služba je dočasne nedostupná.",
} as const;

// Same error format as the .NET API, so the web handles both the same way.
export function problem(status: keyof typeof titles, detail?: string): Response {
  const body: ProblemDetails = { status, title: titles[status], detail };

  return Response.json(body, {
    status,
    headers: { "Content-Type": "application/problem+json" },
  });
}
