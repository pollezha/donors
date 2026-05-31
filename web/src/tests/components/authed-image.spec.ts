import { setActivePinia, createPinia } from "pinia";
import { mount } from "@vue/test-utils";
import { beforeEach, afterEach, describe, expect, it, vi } from "vitest";
import MockAdapter from "axios-mock-adapter";
import { api } from "@/api/client";
import AuthedImage from "@/components/ui/AuthedImage.vue";

// jsdom does not implement URL.createObjectURL / revokeObjectURL
const createObjectURL = vi.fn(() => "blob:fake-url");
const revokeObjectURL = vi.fn();
Object.assign(URL, { createObjectURL, revokeObjectURL });

describe("AuthedImage", () => {
  let mock: MockAdapter;

  beforeEach(() => {
    setActivePinia(createPinia());
    vi.clearAllMocks();
    mock = new MockAdapter(api);
  });

  afterEach(() => {
    mock.restore();
  });

  it("calls api.get with responseType blob and baseURL empty, renders an img", async () => {
    const fakeBlob = new Blob(["img-bytes"], { type: "image/png" });
    mock.onGet("/api/photos/abc/content").reply(200, fakeBlob);

    const wrapper = mount(AuthedImage, {
      props: { src: "/api/photos/abc/content", alt: "test photo" },
    });

    // Wait for the async load to complete
    await new Promise<void>((resolve) => setTimeout(resolve, 50));
    await wrapper.vm.$nextTick();

    // api.get should have been called (axios-mock-adapter records history)
    const req = mock.history.get[0];
    expect(req).toBeDefined();
    expect(req.url).toBe("/api/photos/abc/content");
    expect(req.responseType).toBe("blob");
    // baseURL must be "" so the path is used as-is (avoids double /api prefix)
    expect(req.baseURL).toBe("");

    // URL.createObjectURL should have been called with the blob response
    expect(createObjectURL).toHaveBeenCalledWith(fakeBlob);

    // img should be rendered with the fake object URL
    const img = wrapper.find("img");
    expect(img.exists()).toBe(true);
    expect(img.attributes("src")).toBe("blob:fake-url");
    expect(img.attributes("alt")).toBe("test photo");
  });

  it("revokes object URL on unmount", async () => {
    const fakeBlob = new Blob([], { type: "image/png" });
    mock.onGet("/api/photos/xyz/content").reply(200, fakeBlob);

    const wrapper = mount(AuthedImage, {
      props: { src: "/api/photos/xyz/content" },
    });

    await new Promise<void>((resolve) => setTimeout(resolve, 50));
    await wrapper.vm.$nextTick();

    expect(createObjectURL).toHaveBeenCalled();
    wrapper.unmount();
    expect(revokeObjectURL).toHaveBeenCalledWith("blob:fake-url");
  });

  it("shows a div placeholder on fetch error", async () => {
    mock.onGet("/api/photos/err/content").reply(500);

    const wrapper = mount(AuthedImage, {
      props: { src: "/api/photos/err/content" },
    });

    await new Promise<void>((resolve) => setTimeout(resolve, 50));
    await wrapper.vm.$nextTick();

    expect(wrapper.find("img").exists()).toBe(false);
    expect(wrapper.find("div").exists()).toBe(true);
  });
});
