import { cookies } from "next/headers";

export const API_URL = process.env.API_URL ?? "http://localhost:5169";

export async function apiFetch(path: string, init: RequestInit = {}) {
  const token = (await cookies()).get("token")?.value;

  const headers = new Headers(init.headers);
  if (!(init.body instanceof FormData)) headers.set("Content-Type", "application/json");
  if (token) headers.set("Authorization", `Bearer ${token}`);

  return fetch(`${API_URL}${path}`, { ...init, headers, cache: "no-store" });
}