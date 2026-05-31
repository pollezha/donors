import { setActivePinia, createPinia } from "pinia";
import { beforeEach, describe, expect, it } from "vitest";
import { useAuthStore } from "@/stores/auth";

describe("authStore", () => {
  beforeEach(() => {
    setActivePinia(createPinia());
    localStorage.clear();
  });

  it("starts unauthenticated", () => {
    const s = useAuthStore();
    expect(s.token).toBeNull();
    expect(s.isAuthenticated).toBe(false);
  });

  it("setToken persists to localStorage", () => {
    const s = useAuthStore();
    s.setToken("tok-123", new Date("2030-01-01"));
    expect(s.token).toBe("tok-123");
    expect(s.isAuthenticated).toBe(true);
    expect(localStorage.getItem("auth.token")).toBe("tok-123");
  });

  it("logout clears storage", () => {
    const s = useAuthStore();
    s.setToken("tok", new Date("2030-01-01"));
    s.logout();
    expect(s.token).toBeNull();
    expect(localStorage.getItem("auth.token")).toBeNull();
  });

  it("hydrates from localStorage", () => {
    localStorage.setItem("auth.token", "stored");
    localStorage.setItem("auth.expiresAt", new Date("2030-01-01").toISOString());
    const s = useAuthStore();
    s.hydrate();
    expect(s.token).toBe("stored");
  });
});
