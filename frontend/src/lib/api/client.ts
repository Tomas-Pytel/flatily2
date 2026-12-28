import createClient, { type Middleware } from "openapi-fetch";
import { getAccessToken } from "@/lib/auth/session";
import type { paths } from "./schema";
import type { ProblemDetails } from "./types";

const apiUrl = process.env.NEXT_PUBLIC_API_URL;

export const apiUnavailable =
  "Server neodpovedá. Skontrolujte pripojenie a skúste to znova.";

// Adds the access token to every call.
const authMiddleware: Middleware = {
  async onRequest({ request }) {
    if (!apiUrl) {
      throw new Error("NEXT_PUBLIC_API_URL is not configured.");
    }

    const token = await getAccessToken();
    if (!token) {
      throw new Error("No access token.");
    }

    request.headers.set("Authorization", `Bearer ${token}`);
    return request;
  },
};

// Client for the .NET API. Paths and types come from schema.d.ts, so TypeScript checks every call.
// It throws only when the call fails completely (e.g. no network). API errors are in `error`.
export const api = createClient<paths>({ baseUrl: apiUrl });
api.use(authMiddleware);

// Message for the user from an API error.
export function getErrorMessage(error: ProblemDetails | undefined): string {
  return error?.detail ?? error?.title ?? apiUnavailable;
}
