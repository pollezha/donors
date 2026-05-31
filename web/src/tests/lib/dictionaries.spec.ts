import { describe, expect, it } from "vitest";
import { COUNTRIES, COUNTRY_TO_CC, PASSPORTS, LOCATIONS, EYE_COLORS, HAIR_COLORS } from "@/lib/dictionaries";

describe("dictionaries", () => {
  it("exposes a large country list with familiar English names", () => {
    expect(COUNTRIES.length).toBeGreaterThan(150);
    expect(PASSPORTS).toContain("Russia");
    expect(PASSPORTS).toContain("China");
    expect(PASSPORTS).toContain("Germany");
    expect(LOCATIONS).toBe(PASSPORTS);
  });

  it("maps country names to ISO-2 codes (for flags)", () => {
    expect(COUNTRY_TO_CC["Russia"]).toBe("RU");
    expect(COUNTRY_TO_CC["China"]).toBe("CN");
    expect(COUNTRY_TO_CC["Thailand"]).toBe("TH");
  });

  it("keeps the original eye/hair values and adds more", () => {
    expect(EYE_COLORS).toContain("Green");
    expect(EYE_COLORS.length).toBeGreaterThan(5);
    expect(HAIR_COLORS).toContain("Blonde");
    expect(HAIR_COLORS.length).toBeGreaterThan(5);
  });
});
