import { setActivePinia, createPinia } from "pinia";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import MockAdapter from "axios-mock-adapter";
import { createClient } from "@/api/client";
import { useAuthStore } from "@/stores/auth";

describe("api client", () => {
  beforeEach(() => {
    setActivePinia(createPinia());
    localStorage.clear();
  });

  it("attaches bearer token from auth store", async () => {
    useAuthStore().setToken("tok", new Date(Date.now() + 1e6));
    const client = createClient({ baseURL: "/api" });
    const mock = new MockAdapter(client);
    mock.onGet("/api/x").reply((cfg) => {
      expect(cfg.headers!.Authorization).toBe("Bearer tok");
      return [200, "ok"];
    });
    await client.get("/api/x");
  });

  it("redirects to /login on 401 and clears auth", async () => {
    const auth = useAuthStore();
    auth.setToken("tok", new Date(Date.now() + 1e6));
    const replaceSpy = vi.fn();
    Object.defineProperty(window, "location", { value: { replace: replaceSpy, pathname: "/" }, writable: true });

    const client = createClient({ baseURL: "/api" });
    const mock = new MockAdapter(client);
    mock.onGet("/api/x").reply(401);

    await expect(client.get("/api/x")).rejects.toBeTruthy();
    expect(auth.token).toBeNull();
    expect(replaceSpy).toHaveBeenCalledWith("/login");
  });
});
