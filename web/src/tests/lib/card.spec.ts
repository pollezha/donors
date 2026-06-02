import { describe, expect, it } from "vitest";
import { emptyCard, isDraftDirty } from "@/lib/card";

describe("emptyCard", () => {
  it("returns an all-empty card with sane defaults", () => {
    const c = emptyCard();
    expect(c.name).toBe("");
    expect(c.donorType).toBe("Sperm");
    expect(c.tags).toEqual([]);
    expect(c.age).toBeNull();
    expect(c.passport).toBeNull();
  });
});

describe("isDraftDirty", () => {
  it("is false for a pristine empty card", () => {
    expect(isDraftDirty(emptyCard())).toBe(false);
  });
  it("is true when the name is filled", () => {
    expect(isDraftDirty({ ...emptyCard(), name: "Bob" })).toBe(true);
  });
  it("ignores whitespace-only name", () => {
    expect(isDraftDirty({ ...emptyCard(), name: "   " })).toBe(false);
  });
  it("is true when any nullable field is set", () => {
    expect(isDraftDirty({ ...emptyCard(), age: 30 })).toBe(true);
    expect(isDraftDirty({ ...emptyCard(), passport: "Russia" })).toBe(true);
  });
  it("is true when tags are present", () => {
    expect(isDraftDirty({ ...emptyCard(), tags: ["athletic"] })).toBe(true);
  });
  it("treats an empty-string field as not dirty", () => {
    expect(isDraftDirty({ ...emptyCard(), source: "" })).toBe(false);
  });
  it("ignores server/computed-only fields", () => {
    expect(isDraftDirty({ ...emptyCard(), id: "x", ageGroup: "25-30", createdAt: "now" })).toBe(false);
  });
});
