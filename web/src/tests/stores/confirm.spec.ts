import { setActivePinia, createPinia } from "pinia";
import { beforeEach, describe, expect, it } from "vitest";
import { useConfirmStore } from "@/stores/confirm";

describe("confirmStore", () => {
  beforeEach(() => setActivePinia(createPinia()));

  it("ask opens the dialog with the provided options", () => {
    const s = useConfirmStore();
    s.ask({ title: "T", message: "M", confirmText: "Yes", cancelText: "No", tone: "danger" });
    expect(s.open).toBe(true);
    expect(s.title).toBe("T");
    expect(s.message).toBe("M");
    expect(s.confirmText).toBe("Yes");
    expect(s.cancelText).toBe("No");
    expect(s.tone).toBe("danger");
  });

  it("confirm() resolves true and closes", async () => {
    const s = useConfirmStore();
    const p = s.ask({ title: "x" });
    s.confirm();
    await expect(p).resolves.toBe(true);
    expect(s.open).toBe(false);
  });

  it("cancel() resolves false and closes", async () => {
    const s = useConfirmStore();
    const p = s.ask();
    s.cancel();
    await expect(p).resolves.toBe(false);
    expect(s.open).toBe(false);
  });

  it("reopening resolves the prior pending ask as cancelled", async () => {
    const s = useConfirmStore();
    const first = s.ask();
    const second = s.ask();
    await expect(first).resolves.toBe(false);
    s.confirm();
    await expect(second).resolves.toBe(true);
  });
});
