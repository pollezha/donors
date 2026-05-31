import { describe, expect, it } from "vitest";
import { ccToFlag } from "@/lib/flag-emoji";

describe("ccToFlag", () => {
  it.each([
    ["RU", "🇷🇺"],
    ["UA", "🇺🇦"],
    ["TH", "🇹🇭"],
    ["CN", "🇨🇳"],
    ["VN", "🇻🇳"],
    ["US", "🇺🇸"],
    ["DE", "🇩🇪"],
  ])("%s → %s", (cc, expected) => {
    expect(ccToFlag(cc)).toBe(expected);
  });

  it("returns globe for null", () => {
    expect(ccToFlag(null)).toBe("🌐");
  });

  it("returns globe for empty string", () => {
    expect(ccToFlag("")).toBe("🌐");
  });

  it("returns globe for undefined", () => {
    expect(ccToFlag(undefined)).toBe("🌐");
  });

  it("returns globe for invalid length code", () => {
    expect(ccToFlag("RUS")).toBe("🌐");
  });
});
