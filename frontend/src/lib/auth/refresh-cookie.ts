import { cookies } from "next/headers";

const cookieName = "flatily_refresh_token";

const cookieOptions = {
  // JavaScript on the page cannot read the cookie.
  httpOnly: true,
  // HTTPS only. Turned off in development, because localhost runs on HTTP.
  secure: process.env.NODE_ENV === "production",
  // The browser does not send the cookie with requests from other sites (CSRF).
  sameSite: "strict",
  // Sent only to the auth endpoints, not with every page.
  path: "/api/auth",
} as const;

const thirtyDays = 60 * 60 * 24 * 30;

export async function getRefreshToken(): Promise<string | undefined> {
  const cookieStore = await cookies();
  return cookieStore.get(cookieName)?.value;
}

export async function setRefreshToken(token: string): Promise<void> {
  const cookieStore = await cookies();
  cookieStore.set(cookieName, token, { ...cookieOptions, maxAge: thirtyDays });
}

export async function clearRefreshToken(): Promise<void> {
  const cookieStore = await cookies();
  // Expires the cookie right away. The path must be the same as when it was set.
  cookieStore.set(cookieName, "", { ...cookieOptions, maxAge: 0 });
}
