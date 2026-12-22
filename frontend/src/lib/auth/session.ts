import { getSupabase } from "@/lib/supabase";

// Returns an error message, or null when the user is signed in.
export async function login(
  email: string,
  password: string,
): Promise<string | null> {
  const { error } = await getSupabase().auth.signInWithPassword({
    email,
    password,
  });

  if (!error) {
    return null;
  }
  if (error.code === "invalid_credentials") {
    return "Nesprávny e-mail alebo heslo.";
  }
  if (error.code === "email_not_confirmed") {
    return "Najprv potvrďte svoj e-mail cez odkaz, ktorý sme vám poslali.";
  }
  if (error.status === 429) {
    return "Príliš veľa pokusov. Skúste to znova o chvíľu.";
  }
  return "Prihlásenie sa nepodarilo. Skontrolujte pripojenie a skúste to znova.";
}

// Signs out only this browser, other devices stay signed in.
// The session is removed here even when Supabase does not respond.
export async function logout(): Promise<void> {
  await getSupabase().auth.signOut({ scope: "local" });
}

// Token for the Authorization header, refreshed first when it has expired.
// Null when the user is signed out or the refresh failed.
export async function getAccessToken(): Promise<string | null> {
  const { data } = await getSupabase().auth.getSession();
  return data.session?.access_token ?? null;
}
