import { setActivePinia, createPinia } from "pinia";
import { beforeEach, describe, expect, it } from "vitest";
import MockAdapter from "axios-mock-adapter";
import { api } from "@/api/client";
import { login } from "@/api/auth";

describe("auth api", () => {
  beforeEach(() => {
    setActivePinia(createPinia());
  });

  it("POST /auth/login returns token+expiresAt", async () => {
    const mock = new MockAdapter(api);
    mock.onPost("/api/auth/login").reply(200, {
      token: "tok",
      expiresAt: "2030-01-01T00:00:00Z",
    });

    const r = await login("admin", "pass");
    expect(r.token).toBe("tok");
    expect(r.expiresAt).toBeInstanceOf(Date);
  });
});
