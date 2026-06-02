import { setActivePinia, createPinia } from "pinia";
import { mount, flushPromises } from "@vue/test-utils";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { createRouter, createMemoryHistory } from "vue-router";
import CatalogPage from "@/pages/CatalogPage.vue";
import { useDraftStore } from "@/stores/draft";
import { useDonorsStore } from "@/stores/donors";
import { useDictionariesStore } from "@/stores/dictionaries";
import { useConfirmStore } from "@/stores/confirm";
import { emptyCard } from "@/lib/card";
import { i18n } from "@/i18n";

// No pinia in `plugins`: rely on the active pinia (beforeEach) so the stores the
// test seeds/stubs are the ones the component uses.
function mountCatalog() {
  const router = createRouter({
    history: createMemoryHistory(),
    routes: [{ path: "/", component: { template: "<div/>" } }],
  });
  return { router, mountIt: async () => {
    await router.push("/");
    await router.isReady();
    return mount(CatalogPage, {
      global: {
        plugins: [i18n, router],
        stubs: {
          AppShell: { template: "<div><slot/></div>" },
          SearchInput: true, FilterBar: true, CardGrid: true, DonorModal: true,
        },
      },
    });
  } };
}

async function clickAdd(wrapper: any) {
  const btn = wrapper.findAll("button").find((b: any) => b.text() === i18n.global.t("card.addDonor"));
  await btn!.trigger("click");
  // openCreate is async (router.push); let its microtasks settle before asserting.
  await flushPromises();
}

describe("CatalogPage.openCreate — draft popup", () => {
  beforeEach(() => {
    setActivePinia(createPinia());
    localStorage.clear();
    // Avoid network: stub the data-loading actions the page calls on mount.
    useDonorsStore().fetchList = vi.fn() as any;
    useDictionariesStore().load = vi.fn() as any;
  });

  it("opens directly when there is no draft", async () => {
    const { router, mountIt } = mountCatalog();
    const wrapper = await mountIt();
    await clickAdd(wrapper);
    expect(useConfirmStore().open).toBe(false);
    expect(router.currentRoute.value.query.donor).toBe("new");
  });

  it("asks before opening when a draft exists", async () => {
    useDraftStore().fields = { ...emptyCard(), name: "Bob" };
    const { mountIt } = mountCatalog();
    const wrapper = await mountIt();
    await clickAdd(wrapper);
    expect(useConfirmStore().open).toBe(true);
  });

  it("'Start over' clears the draft and still opens the form", async () => {
    useDraftStore().fields = { ...emptyCard(), name: "Bob" };
    const { router, mountIt } = mountCatalog();
    const wrapper = await mountIt();
    await clickAdd(wrapper);            // dialog open, openCreate suspended on confirm.ask
    useConfirmStore().confirm();        // settle(true) → start over
    await flushPromises();
    expect(useDraftStore().hasDraft).toBe(false);
    expect(router.currentRoute.value.query.donor).toBe("new");
  });

  it("'Resume' keeps the draft and still opens the form", async () => {
    useDraftStore().fields = { ...emptyCard(), name: "Bob" };
    const { router, mountIt } = mountCatalog();
    const wrapper = await mountIt();
    await clickAdd(wrapper);
    useConfirmStore().cancel();         // settle(false) → resume (also the dismiss path)
    await flushPromises();
    expect(useDraftStore().fields?.name).toBe("Bob");
    expect(router.currentRoute.value.query.donor).toBe("new");
  });
});
