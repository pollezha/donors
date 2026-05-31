import { setActivePinia, createPinia } from "pinia";
import { beforeEach, describe, expect, it } from "vitest";
import { useFiltersStore } from "@/stores/filters";

describe("filtersStore", () => {
  beforeEach(() => setActivePinia(createPinia()));

  it("toggleMulti adds/removes value", () => {
    const s = useFiltersStore();
    s.toggleMulti("eyes", "Green");
    expect(s.eyes).toEqual(["Green"]);
    s.toggleMulti("eyes", "Green");
    expect(s.eyes).toEqual([]);
  });

  it("reset clears all filters", () => {
    const s = useFiltersStore();
    s.donorType = "Sperm";
    s.eyes = ["Green"];
    s.reset();
    expect(s.donorType).toBeNull();
    expect(s.eyes).toEqual([]);
  });

  it("hasActive is true with any non-empty filter", () => {
    const s = useFiltersStore();
    expect(s.hasActive).toBe(false);
    s.donorType = "Egg";
    expect(s.hasActive).toBe(true);
  });
});
