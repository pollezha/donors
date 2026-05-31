import { describe, expect, it } from "vitest";
import { parseFiltersFromQuery, filtersToQuery } from "@/lib/url-state";

describe("filters URL state", () => {
  it("parses comma-separated multi-select", () => {
    const f = parseFiltersFromQuery({
      type: "Sperm", eyes: "Green,Blue", search: "ni", page: "2",
    });
    expect(f.donorType).toBe("Sperm");
    expect(f.eyes).toEqual(["Green", "Blue"]);
    expect(f.search).toBe("ni");
    expect(f.page).toBe(2);
  });

  it("round-trips", () => {
    const q = filtersToQuery({
      donorType: "Egg", eyes: ["Brown"], search: "x", page: 1, pageSize: 24,
    });
    expect(q).toEqual({ type: "Egg", eyes: "Brown", search: "x" });
  });

  it("omits empty values", () => {
    const q = filtersToQuery({ donorType: null, eyes: [], search: "", page: 1, pageSize: 24 });
    expect(q).toEqual({});
  });
});
