import type { ProblemDetails } from "@/lib/api/types";
import type { AccessTokenResponse } from "./responses";

// Session in the browser. The access token lives only in this file (in memory),
// the refresh token is in an HttpOnly cookie that JavaScript cannot read.

// "error" means the check failed for now (e.g. no network), not that the user is signed out.
export type AuthStatus = "loading" | "signedIn" | "signedOut" | "error";

const networkError = "Server neodpovedá. Skontrolujte pripojenie a skúste to znova.";

// A token that expires sooner than this is refreshed before use.
const refreshMarginMs = 60_000;

let status: AuthStatus = "loading";
let accessToken: string | null = null;
let expiresAt = 0;
let runningRefresh: Promise<void> | null = null;
const listeners = new Set<() => void>();

export function getStatus(): AuthStatus {
  return status;
}

// Calls the listener on every status change. Returns a function that stops it.
export function subscribe(listener: () => void): () => void {
  listeners.add(listener);
  return () => listeners.delete(listener);
}

function setStatus(newStatus: AuthStatus): void {
  status = newStatus;
  listeners.forEach((listener) => listener());
}

function startSession(token: AccessTokenResponse): void {
  accessToken = token.accessToken;
  expiresAt = Date.now() + token.expiresIn * 1000;
  setStatus("signedIn");
}

function endSession(): void {
  accessToken = null;
  expiresAt = 0;
  setStatus("signedOut");
}

// All tabs share one cookie, so only one tab at a time may change it.
// The browser holds the lock across tabs. Locks are missing on plain HTTP outside localhost.
async function withCookieLock<T>(action: () => Promise<T>): Promise<T> {
  if (!navigator.locks) {
    return action();
  }
  return navigator.locks.request("flatily-auth", action);
}

async function readError(response: Response): Promise<string> {
  const problem: ProblemDetails | null = await response.json().catch(() => null);
  return problem?.detail ?? problem?.title ?? networkError;
}

// Returns an error message, or null when the user is signed in.
export async function login(email: string, password: string): Promise<string | null> {
  try {
    return await withCookieLock(async () => {
      const response = await fetch("/api/auth/login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password }),
      });
      if (!response.ok) {
        return readError(response);
      }

      startSession(await response.json());
      return null;
    });
  } catch {
    return networkError;
  }
}

// Returns an error message, or null when the user is signed out.
export async function logout(): Promise<string | null> {
  try {
    return await withCookieLock(async () => {
      const response = await fetch("/api/auth/logout", { method: "POST" });
      if (!response.ok) {
        return readError(response);
      }

      endSession();
      return null;
    });
  } catch {
    // The cookie is still there, so the user stays signed in.
    return networkError;
  }
}

async function requestRefresh(): Promise<void> {
  try {
    const response = await fetch("/api/auth/refresh", { method: "POST" });
    if (response.ok) {
      startSession(await response.json());
      return;
    }
    if (response.status === 401) {
      endSession();
      return;
    }
  } catch {
    // No network, handled below like any other temporary error.
  }

  // A signed-in user stays signed in, the next API call tries again.
  if (status !== "signedIn") {
    setStatus("error");
  }
}

// When a refresh is already running, everyone waits for the same one.
export function refresh(): Promise<void> {
  runningRefresh ??= withCookieLock(requestRefresh).finally(() => {
    runningRefresh = null;
  });
  return runningRefresh;
}

export function retry(): void {
  setStatus("loading");
  void refresh();
}

// Token for the Authorization header. Null when the user is signed out or the refresh failed.
export async function getAccessToken(): Promise<string | null> {
  if (Date.now() > expiresAt - refreshMarginMs) {
    await refresh();
  }
  return Date.now() < expiresAt ? accessToken : null;
}
