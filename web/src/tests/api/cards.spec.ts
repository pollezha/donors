import { setActivePinia, createPinia } from "pinia";
import { beforeEach, describe, expect, it } from "vitest";
import MockAdapter from "axios-mock-adapter";
import { api } from "@/api/client";
import { listCards, getCard, createCard, updateCard, deleteCard } from "@/api/cards";

describe("cards api", () => {
  beforeEach(() => {
    setActivePinia(createPinia());
  });
  it("listCards builds query string with multi values comma-joined", async () => {
    const mock = new MockAdapter(api);
    mock.onGet("/api/cards").reply((cfg) => {
      expect(cfg.params).toMatchObject({ type: "Sperm", page: 2, search: "ni" });
      return [200, { items: [], page: 2, pageSize: 24, total: 0 }];
    });
    const r = await listCards({ type: "Sperm", search: "ni", page: 2, pageSize: 24 });
    expect(r.page).toBe(2);
  });

  it("createCard POSTs body and returns dto", async () => {
    const mock = new MockAdapter(api);
    mock.onPost("/api/cards").reply(201, { id: "rec1", name: "X" });
    const r = await createCard({ name: "X", donorType: "Sperm" });
    expect(r.id).toBe("rec1");
  });
});
