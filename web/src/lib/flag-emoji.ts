import { COUNTRY_TO_CC } from "./dictionaries";

export function passportToFlag(passport: string | null | undefined): string {
  if (!passport) return "🌐";
  const cc = COUNTRY_TO_CC[passport];
  if (!cc) return "🌐";
  return String.fromCodePoint(
    ...[...cc].map((c) => 0x1f1e6 + (c.charCodeAt(0) - "A".charCodeAt(0))),
  );
}
