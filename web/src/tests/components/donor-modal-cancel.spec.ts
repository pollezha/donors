import { setActivePinia, createPinia } from "pinia";
import { mount, flushPromises } from "@vue/test-utils";
import { beforeEach, describe, expect, it, vi } from "vitest";
import DonorModal from "@/components/modal/DonorModal.vue";
import { useDraftStore } from "@/stores/draft";
import { useConfirmStore } from "@/stores/confirm";
import { emptyCard } from "@/lib/card";
import { i18n } from "@/i18n";

// jsdom does not implement URL.createObjectURL / revokeObjectURL.
Object.assign(URL, { createObjectURL: vi.fn(() => "blob:fake"), revokeObjectURL: vi.fn() });

// Rely on the active pinia (beforeEach) — no pinia in plugins — so the stores the
// test reads are the same ones the component uses.
function mountNew() {
  return mount(DonorModal, {
    props: { id: "new" },
    global: {
      plugins: [i18n],
      stubs: { ModalLeftColumn: true, ModalRightColumn: true },
    },
  });
}

const cancelButton = (wrapper: any) =>
  wrapper.findAll("button").find((b: any) => b.text() === i18n.global.t("modal.cancel"));

describe("DonorModal — Cancel on the Add (new donor) form", () => {
  beforeEach(() => {
    setActivePinia(createPinia());
    localStorage.clear();
    vi.clearAllMocks();
  });

  it("asks for confirmation, then clears the draft and closes on confirm", async () => {
    const store = useDraftStore();
    store.fields = { ...emptyCard(), name: "Bob" };
    const wrapper = mountNew();
    await wrapper.vm.$nextTick();

    const cancelBtn = cancelButton(wrapper);
    expect(cancelBtn, "Cancel button should be present while adding").toBeTruthy();
    await cancelBtn!.trigger("click");

    // It asks first — nothing closed yet, draft still intact.
    expect(useConfirmStore().open).toBe(true);
    expect(wrapper.emitted("close")).toBeFalsy();
    expect(store.hasDraft).toBe(true);

    useConfirmStore().confirm(); // settle(true) = yes, delete
    await flushPromises();

    expect(wrapper.emitted("close")).toBeTruthy();
    expect(store.hasDraft).toBe(false);

    // It must NOT drop into a read-only empty view (Edit button visible).
    const editBtn = wrapper.findAll("button").find((b) => b.text() === i18n.global.t("modal.edit"));
    expect(editBtn, "Edit button must not appear after cancelling a new donor").toBeFalsy();
  });

  it("keeps the draft and stays open when discard is declined", async () => {
    const store = useDraftStore();
    store.fields = { ...emptyCard(), name: "Bob" };
    const wrapper = mountNew();
    await wrapper.vm.$nextTick();

    await cancelButton(wrapper)!.trigger("click");
    useConfirmStore().cancel(); // settle(false) = no, keep editing
    await flushPromises();

    expect(wrapper.emitted("close")).toBeFalsy();
    expect(store.hasDraft).toBe(true);
    expect(store.fields?.name).toBe("Bob");
  });
});
