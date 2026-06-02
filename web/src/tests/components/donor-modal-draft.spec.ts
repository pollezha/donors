import { setActivePinia, createPinia } from "pinia";
import { mount, flushPromises } from "@vue/test-utils";
import { beforeEach, describe, expect, it, vi } from "vitest";
import MockAdapter from "axios-mock-adapter";
import DonorModal from "@/components/modal/DonorModal.vue";
import { api } from "@/api/client";
import { useDraftStore } from "@/stores/draft";
import { useDonorsStore } from "@/stores/donors";
import { emptyCard } from "@/lib/card";
import { i18n } from "@/i18n";

Object.assign(URL, { createObjectURL: vi.fn(() => "blob:fake"), revokeObjectURL: vi.fn() });

// NOTE: do NOT pass a pinia into `plugins` — the component falls back to the
// active pinia (set in beforeEach), so test-seeded store state and the store the
// component reads are the SAME instance. Passing a second pinia would split them.
function mountNew() {
  return mount(DonorModal, {
    props: { id: "new" },
    global: {
      plugins: [i18n],
      stubs: { ModalLeftColumn: true, ModalRightColumn: true },
    },
  });
}

describe("DonorModal — new-donor draft", () => {
  beforeEach(() => {
    setActivePinia(createPinia());
    localStorage.clear();
    vi.clearAllMocks();
  });

  it("hydrates the header from a saved draft (resume)", async () => {
    const store = useDraftStore();
    store.fields = { ...emptyCard(), name: "Resumed Bob" };
    const wrapper = mountNew();
    await wrapper.vm.$nextTick();
    expect(wrapper.find("h2").text()).toBe("Resumed Bob");
  });

  it("Cancel preserves the draft and closes (does not clear)", async () => {
    const store = useDraftStore();
    store.fields = { ...emptyCard(), name: "Keep Me" };
    const wrapper = mountNew();
    await wrapper.vm.$nextTick();

    const cancelBtn = wrapper.findAll("button").find((b) => b.text() === i18n.global.t("modal.cancel"));
    await cancelBtn!.trigger("click");

    expect(wrapper.emitted("close")).toBeTruthy();
    expect(store.hasDraft).toBe(true);
    expect(store.fields?.name).toBe("Keep Me");
  });

  it("persists edits to the draft store and localStorage", async () => {
    const store = useDraftStore();
    const wrapper = mountNew();
    await wrapper.vm.$nextTick();

    // Simulate the user typing into the form (children mutate `draft` directly).
    (wrapper.vm as any).draft.name = "Typed Name";
    await wrapper.vm.$nextTick();

    expect(store.fields?.name).toBe("Typed Name");
    const raw = localStorage.getItem("donors:draft:new");
    expect(raw).toBeTruthy();
    expect(JSON.parse(raw!).fields.name).toBe("Typed Name");
  });

  it("save creates the donor and clears the draft", async () => {
    const mock = new MockAdapter(api);
    mock.onPost("/api/cards").reply(201, { ...emptyCard(), id: "created-1", name: "Bob" });
    useDonorsStore().fetchList = vi.fn() as any; // save() refreshes the list — stub the network

    const store = useDraftStore();
    store.fields = { ...emptyCard(), name: "Bob" };

    const wrapper = mountNew();
    await wrapper.vm.$nextTick();

    const saveBtn = wrapper.findAll("button").find((b) => b.text() === i18n.global.t("modal.save"));
    await saveBtn!.trigger("click");
    await flushPromises();

    expect(wrapper.emitted("saved")).toBeTruthy();
    expect(store.fields).toBeNull();
    expect(store.hasDraft).toBe(false);
    expect(localStorage.getItem("donors:draft:new")).toBeNull();
    mock.restore();
  });
});
