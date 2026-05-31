import { describe, expect, it } from "vitest";
import { computeAgeGroup, computeHeightGroup } from "@/lib/groups";

describe("computeAgeGroup", () => {
  it("returns null for null/undefined", () => {
    expect(computeAgeGroup(null)).toBeNull();
    expect(computeAgeGroup(undefined)).toBeNull();
  });
  it.each([
    [18, "18-24"], [24, "18-24"],
    [25, "25-34"], [34, "25-34"],
    [35, "35-44"], [44, "35-44"],
    [45, "45+"], [60, "45+"],
  ])("age %i -> %s", (age, group) => {
    expect(computeAgeGroup(age)).toBe(group);
  });
});

describe("computeHeightGroup", () => {
  it("returns null for null/undefined", () => {
    expect(computeHeightGroup(null)).toBeNull();
    expect(computeHeightGroup(undefined)).toBeNull();
  });
  it.each([
    [150, "<160"], [159, "<160"],
    [160, "160-169"], [169, "160-169"],
    [170, "170-179"], [179, "170-179"],
    [180, "180+"], [195, "180+"],
  ])("height %i -> %s", (height, group) => {
    expect(computeHeightGroup(height)).toBe(group);
  });
});
