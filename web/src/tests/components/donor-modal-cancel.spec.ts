import { setActivePinia, createPinia } from "pinia";
import { mount } from "@vue/test-utils";
import { beforeEach, describe, expect, it, vi } from "vitest";
import DonorModal from "@/components/modal/DonorModal.vue";
import { i18n } from "@/i18n";

// jsdom does not implement URL.createObjectURL / revokeObjectURL (cancel() may revoke).
Object.assign(URL, { createObjectURL: vi.fn(() => "blob:fake"), revokeObjectURL: vi.fn() });

function mountNew() {
  return mount(DonorModal, {
    props: { id: "new" },
    global: {
      plugins: [createPinia(), i18n],
      // Heavy children are irrelevant to header/Cancel logic — stub them out.
      stubs: { ModalLeftColumn: true, ModalRightColumn: true },
    },
  });
}

describe("DonorModal — Cancel on the Add (new donor) form", () => {
  beforeEach(() => {
    setActivePinia(createPinia());
  });

  it("emits close (aborts add) instead of dropping into an empty read-only view", async () => {
    const wrapper = mountNew();
    await wrapper.vm.$nextTick();

    const cancelBtn = wrapper
      .findAll("button")
      .find((b) => b.text() === i18n.global.t("modal.cancel"));
    expect(cancelBtn, "Cancel button should be present while adding").toBeTruthy();

    await cancelBtn!.trigger("click");

    // Pressing Cancel on a brand-new donor has no saved state to revert to,
    // so it must close the modal rather than switch to a read-only empty form.
    expect(wrapper.emitted("close")).toBeTruthy();

    // And it must NOT leave the user in the read-only view (Edit button visible).
    const editBtn = wrapper
      .findAll("button")
      .find((b) => b.text() === i18n.global.t("modal.edit"));
    expect(editBtn, "Edit button must not appear after cancelling a new donor").toBeFalsy();
  });
});
