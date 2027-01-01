import { Suspense } from "react";
import { redirect } from "next/navigation";
import { logout } from "@/app/actions/auth";
import { apiFetch } from "@/lib/api";

async function Profile() {
  const res = await apiFetch("/api/auth/me");
  if (res.status === 401) redirect("/login");
  if (!res.ok) throw new Error("Could not load your profile");

  const user: { name: string; role: string } = await res.json();

  return (
    <>
      <h1 className="text-2xl font-bold">Welcome, {user.name}</h1>
      <p className="my-2">Role: {user.role}</p>
      <form action={logout}>
        <button className="rounded border px-4 py-2">Log out</button>
      </form>
    </>
  );
}

export default function DashboardPage() {
  return (
    <main className="mx-auto max-w-2xl p-8">
      <Suspense fallback={<p>Loading...</p>}>
        <Profile />
      </Suspense>
    </main>
  );
}