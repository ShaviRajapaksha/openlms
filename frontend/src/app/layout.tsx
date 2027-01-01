import type { CSSProperties } from "react";
import { getSettings } from "@/lib/settings";
import "./globals.css";

export default async function RootLayout({ children }: { children: React.ReactNode }) {
  const s = await getSettings();

  const theme = {
    "--primary": s.primaryColor,
    backgroundColor: s.backgroundColor,
    color: s.textColor,
    fontFamily: `'${s.fontFamily}', sans-serif`,
  } as CSSProperties;

  return (
    <html lang="en">
      <body style={theme} className="min-h-screen">
        <link rel="stylesheet" precedence="default"
          href={`https://fonts.googleapis.com/css2?family=${s.fontFamily}:wght@400;700&display=swap`} />
        <header className="flex items-center gap-3 border-b p-4">
          {s.logoUrl && <img src={s.logoUrl} alt="" className="h-10" />}
          <span className="text-xl font-bold">{s.siteName}</span>
        </header>
        {children}
      </body>
    </html>
  );
}