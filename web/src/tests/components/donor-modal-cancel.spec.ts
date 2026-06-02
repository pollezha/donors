import { setActivePinia, createPinia } from "pinia";
import { mount, flushPromises } from "@vue/test-utils";
import { beforeEach, describe, expect, it, vi } from "vitest";
import DonorModal from "@/components/modal/DonorModal.vue";
import { listPhotos, uploadPhoto, deletePhoto } from "@/api/photos";
import { useDraftStore } from "@/stores/draft";
import { useDonorsStore } from "@/stores/donors";
import { useConfirmStore } from "@/stores/confirm";
import { emptyCard } from "@/lib/card";
import { i18n } from "@/i18n";

// jsdom does not implement URL.createObjectURL / revokeObjectURL.
Object.assign(URL, { createObjectURL: vi.fn(() => "blob:fake"), revokeObjectURL: vi.fn() });

// Existing-donor mount fetches photos — keep it offline.
vi.mock("@/api/photos", () => ({
  listPhotos: vi.fn().mockResolvedValue([]),
  uploadPhoto: vi.fn(),
  deletePhoto: vi.fn(),
  photoContentUrl: (id: string) => `/api/photos/${id}/content`,
}));

// Rely on the active pinia (beforeEach) — no pinia in plugins — so the stores the
// test reads are the same ones the component uses.
function mountNew() {
  return mount(DonorModal, {
    props: { id: "new" },
    global: { plugins: [i18n], stubs: { teleport: true, ModalLeftColumn: true, ModalRightColumn: true } },
  });
}

function mountExisting(card: any) {
  const donors = useDonorsStore();
  donors.current = card;
  donors.fetchOne = vi.fn().mockResolvedValue(undefined) as any; // current already seeded
  return mount(DonorModal, {
    props: { id: card.id },
    global: { plugins: [i18n], stubs: { teleport: true, ModalLeftColumn: true, ModalRightColumn: true } },
  });
}

const byText = (wrapper: any, key: string) =>
  wrapper.findAll("button").find((b: any) => b.text() === i18n.global.t(key));

describe("DonorModal — Cancel: confirm only when something changed", () => {
  beforeEach(() => {
    setActivePinia(createPinia());
    localStorage.clear();
    vi.clearAllMocks();
    vi.mocked(listPhotos).mockResolvedValue([]); // default: no photos
  });

  const mainPhoto = {
    id: "old-main", donorId: "d1", category: "Main" as const,
    orderIndex: 0, url: null, contentType: null, createdAt: "",
  };

  // --- New donor (Add form) ---

  it("new donor: asks, then clears the draft and closes on confirm", async () => {
    const store = useDraftStore();
    store.fields = { ...emptyCard(), name: "Bob" };
    const wrapper = mountNew();
    await wrapper.vm.$nextTick();

    await byText(wrapper, "modal.cancel")!.trigger("click");
    expect(useConfirmStore().open).toBe(true);
    expect(wrapper.emitted("close")).toBeFalsy();
    expect(store.hasDraft).toBe(true);

    useConfirmStore().confirm();
    await flushPromises();

    expect(wrapper.emitted("close")).toBeTruthy();
    expect(store.hasDraft).toBe(false);
    expect(byText(wrapper, "modal.edit"), "no read-only Edit view after cancel").toBeFalsy();
  });

  it("new donor: keeps the draft and stays open when declined", async () => {
    const store = useDraftStore();
    store.fields = { ...emptyCard(), name: "Bob" };
    const wrapper = mountNew();
    await wrapper.vm.$nextTick();

    await byText(wrapper, "modal.cancel")!.trigger("click");
    useConfirmStore().cancel();
    await flushPromises();

    expect(wrapper.emitted("close")).toBeFalsy();
    expect(store.hasDraft).toBe(true);
  });

  it("new donor: closes WITHOUT asking when nothing was entered", async () => {
    const wrapper = mountNew(); // no seeded draft → empty form
    await wrapper.vm.$nextTick();

    await byText(wrapper, "modal.cancel")!.trigger("click");
    await flushPromises();

    expect(useConfirmStore().open).toBe(false); // not dirty → no popup
    expect(wrapper.emitted("close")).toBeTruthy();
  });

  // --- Existing donor (edit) ---

  it("existing donor: asks before discarding edited fields", async () => {
    const wrapper = mountExisting({ ...emptyCard(), id: "d1", name: "Original" });
    await flushPromises();

    await byText(wrapper, "modal.edit")!.trigger("click"); // enter edit mode
    (wrapper.vm as any).draft.name = "Changed";
    await wrapper.vm.$nextTick();

    await byText(wrapper, "modal.cancel")!.trigger("click");
    expect(useConfirmStore().open).toBe(true);
  });

  it("existing donor: reverts WITHOUT asking when nothing changed", async () => {
    const wrapper = mountExisting({ ...emptyCard(), id: "d1", name: "Original" });
    await flushPromises();

    await byText(wrapper, "modal.edit")!.trigger("click"); // enter edit mode, no edits
    await byText(wrapper, "modal.cancel")!.trigger("click");
    await flushPromises();

    expect(useConfirmStore().open).toBe(false); // not dirty → no popup
    expect(byText(wrapper, "modal.edit"), "back to view mode").toBeTruthy();
  });

  it("existing donor: a changed Main photo is reverted on Cancel (the reported bug)", async () => {
    vi.mocked(listPhotos).mockResolvedValue([mainPhoto]);
    const wrapper = mountExisting({ ...emptyCard(), id: "d1", name: "Original" });
    await flushPromises();
    await byText(wrapper, "modal.edit")!.trigger("click");

    // Replace the Main photo — deferred, shown as a local preview, nothing uploaded yet.
    (wrapper.vm as any).addPhoto("Main", new File([], "new.png"));
    await wrapper.vm.$nextTick();
    expect((wrapper.vm as any).mainItem.localUrl).toBeTruthy();
    expect(uploadPhoto).not.toHaveBeenCalled();
    expect(deletePhoto).not.toHaveBeenCalled();

    // Cancel → confirm discard → no server calls, Main reverts to the saved photo.
    await byText(wrapper, "modal.cancel")!.trigger("click");
    useConfirmStore().confirm();
    await flushPromises();

    expect(uploadPhoto).not.toHaveBeenCalled();
    expect(deletePhoto).not.toHaveBeenCalled();
    expect((wrapper.vm as any).mainItem.photoId).toBe("old-main");
  });
});
