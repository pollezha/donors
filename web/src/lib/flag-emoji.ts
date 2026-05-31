/**
 * Converts a 2-letter ISO country code to a flag emoji using regional indicator codepoints.
 * Returns "🌐" for falsy or invalid input.
 */
export function ccToFlag(cc: string | null | undefined): string {
  if (!cc || cc.length !== 2) return "🌐";
  return String.fromCodePoint(
    ...[...cc.toUpperCase()].map((c) => 0x1f1e6 + (c.charCodeAt(0) - "A".charCodeAt(0))),
  );
}
