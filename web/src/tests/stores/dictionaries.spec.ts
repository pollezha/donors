import { setActivePinia, createPinia } from "pinia";
import { beforeEach, describe, expect, it } from "vitest";
import MockAdapter from "axios-mock-adapter";
import { api } from "@/api/client";
import { useDictionariesStore } from "@/stores/dictionaries";

const MOCK_PAYLOAD = {
  eyes: [
    { id: "e-blue", value: "Blue", code: "blue" },
    { id: "e-green", value: "Green", code: "green" },
  ],
  hair: [
    { id: "h-black", value: "Black", code: "black" },
  ],
  blood: [
    { id: "b-a1p", value: "A(1)+", code: null },
  ],
  country: [
    { id: "c-ru", value: "Russia", code: "RU" },
    { id: "c-de", value: "Germany", code: "DE" },
  ],
};

describe("dictionariesStore", () => {
  let mock: MockAdapter;

  beforeEach(() => {
    setActivePinia(createPinia());
    mock = new MockAdapter(api);
    mock.onGet("/api/dictionaries").reply(200, MOCK_PAYLOAD);
  });

  it("load() populates id option lists", async () => {
    const store = useDictionariesStore();
    await store.load();
    expect(store.eyeOptions).toContain("e-blue");
    expect(store.eyeOptions).toContain("e-green");
    expect(store.passportOptions).toContain("c-ru");
    expect(store.passportOptions).toContain("c-de");
    expect(store.locationOptions).toContain("c-ru");
  });

  it("valueOf and codeOf resolve entry by id", async () => {
    const store = useDictionariesStore();
    await store.load();
    expect(store.valueOf("c-ru")).toBe("Russia");
    expect(store.codeOf("c-ru")).toBe("RU");
    expect(store.valueOf("e-blue")).toBe("Blue");
  });

  it("valueOf returns empty string for unknown id", async () => {
    const store = useDictionariesStore();
    await store.load();
    expect(store.valueOf("nope")).toBe("");
    expect(store.valueOf(null)).toBe("");
    expect(store.codeOf("nope")).toBeNull();
  });

  it("flagFor returns correct emoji for known country id", async () => {
    const store = useDictionariesStore();
    await store.load();
    expect(store.flagFor("c-ru")).toBe("🇷🇺");
  });

  it("flagFor returns globe for unknown id and null", async () => {
    const store = useDictionariesStore();
    await store.load();
    expect(store.flagFor("nope")).toBe("🌐");
    expect(store.flagFor(null)).toBe("🌐");
    expect(store.flagFor(undefined)).toBe("🌐");
  });

  it("second load() call does not refetch", async () => {
    const store = useDictionariesStore();
    await store.load();
    await store.load();
    expect(mock.history.get.length).toBe(1);
  });
});
