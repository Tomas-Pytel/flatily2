"use client";
import { useEffect, useState } from "react";
import { getSupabase } from "@/lib/supabase";

export type AuthStatus = "loading" | "signedIn" | "signedOut";

// Current sign-in status, the component re-renders when it changes (also from another tab).
export function useAuthStatus(): AuthStatus {
  const [status, setStatus] = useState<AuthStatus>("loading");

  useEffect(() => {
    // Supabase calls this once at the start and then on every change.
    const { data } = getSupabase().auth.onAuthStateChange((_event, session) => {
      setStatus(session ? "signedIn" : "signedOut");
    });

    return () => data.subscription.unsubscribe();
  }, []);

  return status;
}
