"use server";

import { cookies } from "next/headers";
import { redirect } from "next/navigation";
import { apiFetch } from "@/lib/api";

export type AuthState = { error?: string; email?: string; fullName?: string };

async function authenticate(path: string, formData: FormData): Promise<AuthState> {
  const body = Object.fromEntries(
    ["fullName", "email", "password"].map((k) => [k, String(formData.get(k) ?? "")])
  );
  const values = { email: body.email, fullName: body.fullName };

  let res: Response;
  try {
    res = await apiFetch(path, { method: "POST", body: JSON.stringify(body) });
  } catch {
    return { ...values, error: "Cannot reach the server" };
  }

  if (!res.ok) {
    const messages: Record<number, string> = {
      400: "Please check your details",
      401: "Wrong email or password",
      409: "Email is already registered",
      429: "Too many attempts. Wait a minute.",
    };
    return { ...values, error: messages[res.status] ?? "Something went wrong" };
  }

  const { token } = await res.json();
  (await cookies()).set("token", token, {
    httpOnly: true,
    secure: process.env.NODE_ENV === "production",
    sameSite: "lax",
    path: "/",
    maxAge: 60 * 60 * 2, // same as the token: 2 hours
  });

  redirect("/dashboard");
}

export async function login(_: AuthState, formData: FormData) {
  return authenticate("/api/auth/login", formData);
}

export async function register(_: AuthState, formData: FormData) {
  return authenticate("/api/auth/register", formData);
}

export async function logout() {
  (await cookies()).delete("token");
  redirect("/login");
}