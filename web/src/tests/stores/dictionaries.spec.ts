import { setActivePinia, createPinia } from "pinia";
import { beforeEach, describe, expect, it } from "vitest";
import MockAdapter from "axios-mock-adapter";
import { api } from "@/api/client";
import { useDictionariesStore } from "@/stores/dictionaries";

const MOCK_PAYLOAD = {
  eyes: [
    { value: "Blue", code: null },
    { value: "Green", code: null },
  ],
  hair: [
    { value: "Black", code: null },
  ],
  blood: [
    { value: "A(1)+", code: null },
  ],
  country: [
    { value: "Russia", code: "RU" },
    { value: "Germany", code: "DE" },
  ],
};

describe("dictionariesStore", () => {
  let mock: MockAdapter;

  beforeEach(() => {
    setActivePinia(createPinia());
    mock = new MockAdapter(api);
    mock.onGet("/api/dictionaries").reply(200, MOCK_PAYLOAD);
  });

  it("load() populates eyeColors and passports", async () => {
    const store = useDictionariesStore();
    await store.load();
    expect(store.eyeColors).toContain("Blue");
    expect(store.eyeColors).toContain("Green");
    expect(store.passports).toContain("Russia");
    expect(store.passports).toContain("Germany");
  });

  it("load() builds countryToCc correctly", async () => {
    const store = useDictionariesStore();
    await store.load();
    expect(store.countryToCc["Russia"]).toBe("RU");
    expect(store.countryToCc["Germany"]).toBe("DE");
  });

  it("flagFor returns correct emoji for known country", async () => {
    const store = useDictionariesStore();
    await store.load();
    expect(store.flagFor("Russia")).toBe("🇷🇺");
  });

  it("flagFor returns globe for unknown country", async () => {
    const store = useDictionariesStore();
    await store.load();
    expect(store.flagFor("Nowhere")).toBe("🌐");
  });

  it("flagFor returns globe for null/undefined", async () => {
    const store = useDictionariesStore();
    await store.load();
    expect(store.flagFor(null)).toBe("🌐");
    expect(store.flagFor(undefined)).toBe("🌐");
  });

  it("second load() call does not refetch", async () => {
    const store = useDictionariesStore();
    await store.load();
    await store.load();
    // Only one GET should have been made
    expect(mock.history.get.length).toBe(1);
  });
});
