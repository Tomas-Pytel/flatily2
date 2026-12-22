import { z } from "zod";
import { setRefreshToken } from "@/lib/auth/refresh-cookie";
import { problem, type AccessTokenResponse } from "@/lib/auth/responses";
import { createSupabaseClient } from "@/lib/auth/supabase";

const loginSchema = z.object({
  email: z.email(),
  password: z.string().min(1),
});

export async function POST(request: Request): Promise<Response> {
  // A form on another site cannot send JSON, so it cannot sign the user in to a foreign account.
  if (!request.headers.get("content-type")?.startsWith("application/json")) {
    return problem(400);
  }

  const body: unknown = await request.json().catch(() => null);
  const credentials = loginSchema.safeParse(body);
  if (!credentials.success) {
    return problem(400, "Zadajte platný e-mail a heslo.");
  }

  const supabase = createSupabaseClient();
  const { data, error } = await supabase.auth.signInWithPassword(credentials.data);

  if (error) {
    if (error.code === "invalid_credentials") {
      return problem(401, "Nesprávny e-mail alebo heslo.");
    }
    if (error.code === "email_not_confirmed") {
      return problem(401, "Najprv potvrďte svoj e-mail cez odkaz, ktorý sme vám poslali.");
    }
    if (error.status === 429) {
      return problem(429);
    }

    console.error("Login failed:", error.status, error.code);
    return problem(503, "Prihlásenie teraz nefunguje. Skúste to znova o chvíľu.");
  }

  await setRefreshToken(data.session.refresh_token);

  const response: AccessTokenResponse = {
    accessToken: data.session.access_token,
    expiresIn: data.session.expires_in,
  };
  return Response.json(response);
}
