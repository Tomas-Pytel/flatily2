import { clearRefreshToken, getRefreshToken } from "@/lib/auth/refresh-cookie";
import { createSupabaseClient } from "@/lib/auth/supabase";

export async function POST(): Promise<Response> {
  const refreshToken = await getRefreshToken();

  // Clear the cookie first, so the user is signed out here even when Supabase does not respond.
  await clearRefreshToken();

  if (refreshToken) {
    const supabase = createSupabaseClient();

    // Supabase needs a session to end it, so load it from the refresh token.
    const { error } = await supabase.auth.refreshSession({ refresh_token: refreshToken });

    if (!error) {
      // "local" ends only this session, other devices stay signed in.
      const { error: signOutError } = await supabase.auth.signOut({ scope: "local" });
      if (signOutError) {
        console.error("Sign out failed:", signOutError.status, signOutError.code);
      }
    }
  }

  return new Response(null, { status: 204 });
}
