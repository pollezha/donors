import { describe, expect, it } from "vitest";
import { decodeJwtExp } from "@/lib/jwt";

describe("decodeJwtExp", () => {
  it("reads exp claim", () => {
    // header.payload.sig — payload = {"exp":1893456000}
    const payload = btoa(JSON.stringify({ exp: 1893456000 }))
      .replace(/=/g, "").replace(/\+/g, "-").replace(/\//g, "_");
    const tok = `aaa.${payload}.sig`;
    expect(decodeJwtExp(tok)?.getTime()).toBe(1893456000 * 1000);
  });

  it("returns null on garbage", () => {
    expect(decodeJwtExp("garbage")).toBeNull();
  });
});
