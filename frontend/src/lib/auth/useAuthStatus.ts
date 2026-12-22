"use client";
import { useEffect, useSyncExternalStore } from "react";
import { getStatus, refresh, subscribe, type AuthStatus } from "./session";

// Current sign-in status, the component re-renders when it changes.
export function useAuthStatus(): AuthStatus {
  // The server does not know the status, so it always renders "loading".
  const status = useSyncExternalStore<AuthStatus>(subscribe, getStatus, () => "loading");

  // After a page load the memory is empty, so ask for a new token.
  useEffect(() => {
    if (getStatus() === "loading") {
      void refresh();
    }
  }, []);

  return status;
}
