import {
  clearRefreshToken,
  getRefreshToken,
  setRefreshToken,
} from "@/lib/auth/refresh-cookie";
import { problem, type AccessTokenResponse } from "@/lib/auth/responses";
import { createSupabaseClient } from "@/lib/auth/supabase";

// Supabase rejected the refresh token for good, the user must sign in again.
const sessionEndedCodes = [
  "refresh_token_not_found",
  "refresh_token_already_used",
  "session_not_found",
  "session_expired",
  "user_not_found",
  "user_banned",
];

export async function POST(): Promise<Response> {
  const refreshToken = await getRefreshToken();
  if (!refreshToken) {
    return problem(401);
  }

  const supabase = createSupabaseClient();
  const { data, error } = await supabase.auth.refreshSession({
    refresh_token: refreshToken,
  });

  if (error?.code && sessionEndedCodes.includes(error.code)) {
    await clearRefreshToken();
    return problem(401, "Prihlásenie vypršalo. Prihláste sa znova.");
  }

  // Other errors are temporary (e.g. Supabase is down), so the cookie stays and the web can try again.
  if (error || !data.session) {
    if (error?.status === 429) {
      return problem(429);
    }

    console.error("Token refresh failed:", error?.status, error?.code);
    return problem(503);
  }

  // Supabase returns a new refresh token every time, the old one stops working.
  await setRefreshToken(data.session.refresh_token);

  const response: AccessTokenResponse = {
    accessToken: data.session.access_token,
    expiresIn: data.session.expires_in,
  };
  return Response.json(response);
}
