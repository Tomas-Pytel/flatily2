import { createClient, type SupabaseClient } from "@supabase/supabase-js";

// Only for Route Handlers, never import this in a client component.
// Create a new client for every request: a shared one could mix sessions of different users.
export function createSupabaseClient(): SupabaseClient {
  const url = process.env.SUPABASE_URL;
  const key = process.env.SUPABASE_PUBLISHABLE_KEY;

  if (!url || !key) {
    throw new Error("SUPABASE_URL or SUPABASE_PUBLISHABLE_KEY is not configured.");
  }

  return createClient(url, key, {
    auth: { persistSession: false, autoRefreshToken: false },
  });
}
