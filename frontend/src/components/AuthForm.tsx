"use client";

import Link from "next/link";
import { useActionState } from "react";
import { login, register, type AuthState } from "@/app/actions/auth";

const input = "w-full rounded border p-2";

export default function AuthForm({ mode }: { mode: "login" | "register" }) {
  const isLogin = mode === "login";
  const [state, action, pending] = useActionState<AuthState, FormData>(
    isLogin ? login : register,
    {}
  );

  return (
    <main className="mx-auto mt-24 max-w-sm p-4">
      <h1 className="mb-6 text-2xl font-bold">{isLogin ? "Log in" : "Create account"}</h1>

      <form action={action} className="space-y-3">
        {!isLogin && (
          <input name="fullName" placeholder="Full name" required maxLength={100}
            defaultValue={state.fullName} className={input} />
        )}
        <input name="email" type="email" placeholder="Email" required
          defaultValue={state.email} className={input} />
        <input name="password" type="password" placeholder="Password" required
          minLength={isLogin ? undefined : 8} className={input} />

        {state.error && <p role="alert" className="text-red-600">{state.error}</p>}

        <button disabled={pending}
          className="w-full rounded bg-(--primary) p-2 text-white disabled:opacity-50">
          {pending ? "Please wait..." : isLogin ? "Log in" : "Register"}
        </button>
      </form>

      <Link href={isLogin ? "/register" : "/login"} className="mt-4 block underline">
        {isLogin ? "Create an account" : "I already have an account"}
      </Link>
    </main>
  );
}