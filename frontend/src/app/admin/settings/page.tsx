import { Suspense } from "react";
import { redirect } from "next/navigation";
import { apiFetch } from "@/lib/api";
import { getSettings } from "@/lib/settings";
import SettingsForm from "./SettingsForm";

async function AdminSettings() {
  const res = await apiFetch("/api/auth/me");
  if (!res.ok || (await res.json()).role !== "Admin") redirect("/login");

  return <SettingsForm settings={await getSettings()} />;
}

export default function SettingsPage() {
  return (
    <main className="mx-auto max-w-md p-8">
      <h1 className="mb-6 text-2xl font-bold">Appearance</h1>
      <Suspense fallback={<p>Loading...</p>}>
        <AdminSettings />
      </Suspense>
    </main>
  );
}