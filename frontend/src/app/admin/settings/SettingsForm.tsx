"use client";

import { useActionState } from "react";
import { saveSettings } from "@/app/actions/settings";
import type { Settings } from "@/lib/settings";

export default function SettingsForm({ settings }: { settings: Settings }) {
  const [message, action, pending] = useActionState(saveSettings, "");

  return (
    <form key={JSON.stringify(settings)} action={action} className="space-y-4">
      <label className="block">Site name
        <input name="siteName" defaultValue={settings.siteName} required maxLength={60}
          className="block w-full rounded border p-2" />
      </label>

      {(["primaryColor", "backgroundColor", "textColor"] as const).map((name) => (
        <label key={name} className="flex items-center gap-3">
          <input type="color" name={name} defaultValue={settings[name]} />
          {name.replace("Color", " color")}
        </label>
      ))}

      <label className="block">Font
        <select name="fontFamily" defaultValue={settings.fontFamily}
          className="block w-full rounded border p-2">
          {["Inter", "Poppins", "Roboto", "Lora"].map((f) => <option key={f}>{f}</option>)}
        </select>
      </label>

      <label className="block">Logo
        <input type="file" name="logo" accept="image/png,image/jpeg,image/webp" className="block" />
      </label>

      <button disabled={pending} className="rounded bg-(--primary) px-4 py-2 text-white">
        {pending ? "Saving..." : "Save"}
      </button>
      <p role="status">{message}</p>
    </form>
  );
}