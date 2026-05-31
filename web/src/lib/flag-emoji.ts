const COUNTRY_TO_CC: Record<string, string> = {
  Russia: "RU", Ukraine: "UA", Belarus: "BY", Kazakhstan: "KZ",
  Thailand: "TH", China: "CN", Vietnam: "VN",
};

export function passportToFlag(passport: string | null | undefined): string {
  if (!passport) return "🌐";
  const cc = COUNTRY_TO_CC[passport];
  if (!cc) return "🌐";
  return String.fromCodePoint(
    ...[...cc].map((c) => 0x1f1e6 + (c.charCodeAt(0) - "A".charCodeAt(0))),
  );
}
