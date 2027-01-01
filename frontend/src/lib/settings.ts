import { cacheLife, cacheTag } from "next/cache";
import { API_URL } from "./api";

export type Settings = {
  siteName: string;
  logoUrl: string | null;
  primaryColor: string;
  backgroundColor: string;
  textColor: string;
  fontFamily: string;
};

const defaults: Settings = {
  siteName: "OpenLMS", logoUrl: null, primaryColor: "#2563eb",
  backgroundColor: "#ffffff", textColor: "#111827", fontFamily: "Inter",
};

export async function getSettings(): Promise<Settings> {
  "use cache";
  cacheTag("settings");
  cacheLife("minutes");

  try {
    const res = await fetch(`${API_URL}/api/settings`);
    return res.ok ? await res.json() : defaults;
  } catch {
    return defaults;
  }
}