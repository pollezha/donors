import { setActivePinia, createPinia } from "pinia";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { useDraftStore } from "@/stores/draft";
import { emptyCard } from "@/lib/card";

// jsdom lacks object-URL APIs.
Object.assign(URL, { createObjectURL: vi.fn(() => "blob:fake"), revokeObjectURL: vi.fn() });

const KEY = "donors:draft:new";

describe("draft store", () => {
  beforeEach(() => {
    setActivePinia(createPinia());
    localStorage.clear();
    vi.clearAllMocks();
  });

  it("persists a dirty draft to localStorage", () => {
    const s = useDraftStore();
    s.setFields({ ...emptyCard(), name: "Bob" });
    expect(s.fields?.name).toBe("Bob");
    const raw = localStorage.getItem(KEY);
    expect(raw).toBeTruthy();
    expect(JSON.parse(raw!).fields.name).toBe("Bob");
  });

  it("does not persist a pristine (empty) draft", () => {
    const s = useDraftStore();
    s.setFields(emptyCard());
    expect(localStorage.getItem(KEY)).toBeNull();
  });

  it("clears a previously-persisted draft when it is emptied", () => {
    const s = useDraftStore();
    s.setFields({ ...emptyCard(), name: "Bob" });
    expect(localStorage.getItem(KEY)).toBeTruthy();
    s.setFields(emptyCard());
    expect(localStorage.getItem(KEY)).toBeNull();
  });

  it("hydrates fields from localStorage", () => {
    localStorage.setItem(KEY, JSON.stringify({ fields: { ...emptyCard(), name: "Ann" }, updatedAt: 5 }));
    const s = useDraftStore();
    s.hydrate();
    expect(s.fields?.name).toBe("Ann");
  });

  it("hydrate is a no-op when localStorage is empty", () => {
    const s = useDraftStore();
    s.hydrate();
    expect(s.fields).toBeNull();
    expect(s.updatedAt).toBe(0);
  });

  it("treats corrupt JSON as no draft", () => {
    localStorage.setItem(KEY, "{not json");
    const s = useDraftStore();
    s.hydrate();
    expect(s.fields).toBeNull();
  });

  it("backfills a structurally-partial persisted draft to a full card", () => {
    // e.g. an older app version or a hand-edited entry that lacks most fields.
    localStorage.setItem(KEY, JSON.stringify({ fields: { name: "Partial" }, updatedAt: 1 }));
    const s = useDraftStore();
    s.hydrate();
    expect(s.fields?.name).toBe("Partial");
    expect(s.fields?.tags).toEqual([]); // backfilled from emptyCard()
    expect(() => s.hasDraft).not.toThrow();
    expect(s.hasDraft).toBe(true);
  });

  it("hasDraft reflects dirty fields or pending photos", () => {
    const s = useDraftStore();
    expect(s.hasDraft).toBe(false);
    s.setFields({ ...emptyCard(), name: "Bob" });
    expect(s.hasDraft).toBe(true);
    s.setFields(emptyCard());
    expect(s.hasDraft).toBe(false);
    s.addPendingPhoto("Gallery", new File([], "a.png"));
    expect(s.hasDraft).toBe(true);
  });

  it("addPendingPhoto replaces a prior pending Main and revokes its url", () => {
    const s = useDraftStore();
    s.addPendingPhoto("Main", new File([], "a.png"));
    s.addPendingPhoto("Main", new File([], "b.png"));
    expect(s.pendingPhotos.filter((p) => p.category === "Main")).toHaveLength(1);
    expect(URL.revokeObjectURL).toHaveBeenCalled();
  });

  it("removePendingPhoto revokes and removes by tempId", () => {
    const s = useDraftStore();
    s.addPendingPhoto("Gallery", new File([], "a.png"));
    const id = s.pendingPhotos[0].tempId;
    s.removePendingPhoto(id);
    expect(s.pendingPhotos).toHaveLength(0);
    expect(URL.revokeObjectURL).toHaveBeenCalledWith("blob:fake");
  });

  it("clear wipes fields, pending photos and localStorage", () => {
    const s = useDraftStore();
    s.setFields({ ...emptyCard(), name: "Bob" });
    s.addPendingPhoto("Gallery", new File([], "a.png"));
    s.clear();
    expect(s.fields).toBeNull();
    expect(s.pendingPhotos).toHaveLength(0);
    expect(localStorage.getItem(KEY)).toBeNull();
    expect(URL.revokeObjectURL).toHaveBeenCalled();
  });
});
