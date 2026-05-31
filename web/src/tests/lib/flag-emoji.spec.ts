import { describe, expect, it } from "vitest";
import { passportToFlag } from "@/lib/flag-emoji";

describe("passportToFlag", () => {
  it.each([
    ["Russia", "🇷🇺"],
    ["Ukraine", "🇺🇦"],
    ["Thailand", "🇹🇭"],
    ["China", "🇨🇳"],
    ["Vietnam", "🇻🇳"],
  ])("%s → %s", (passport, expected) => {
    expect(passportToFlag(passport)).toBe(expected);
  });

  it("returns globe for unknown", () => {
    expect(passportToFlag("Atlantis")).toBe("🌐");
  });
});
