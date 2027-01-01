"use server";

import { updateTag } from "next/cache";
import { apiFetch } from "@/lib/api";

export async function saveSettings(_: string, formData: FormData) {
  const keys = ["siteName", "primaryColor", "backgroundColor", "textColor", "fontFamily"];
  const body = Object.fromEntries(keys.map((k) => [k, formData.get(k)]));

  const res = await apiFetch("/api/settings", { method: "PUT", body: JSON.stringify(body) });
  if (!res.ok) return "Could not save. Check that you are logged in as admin.";

  let message = "Saved";
  const logo = formData.get("logo") as File;

  if (logo.size > 0) {
    const upload = new FormData();
    upload.set("file", logo);
    const result = await apiFetch("/api/settings/logo", { method: "POST", body: upload });
    if (!result.ok) message = "Theme saved, but the logo must be PNG, JPG or WEBP under 2 MB";
  }

  updateTag("settings");
  return message;
}