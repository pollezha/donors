import { describe, expect, it } from "vitest";
import { i18n } from "@/i18n";
import { enumLabel } from "@/lib/enum-labels";

describe("enumLabel", () => {
  it("returns localized eyes value", () => {
    expect(enumLabel("eyes", "Green")).toBe("Green");
    i18n.global.locale.value = "cn";
    expect(enumLabel("eyes", "Green")).toBe("绿色");
    i18n.global.locale.value = "en";
  });

  it("returns canonical key when missing", () => {
    expect(enumLabel("eyes", "Mauve")).toBe("Mauve");
  });
});
