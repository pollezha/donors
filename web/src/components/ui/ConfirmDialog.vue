<template>
  <div
    v-if="store.open"
    class="fixed inset-0 z-[60] bg-black/50 grid place-items-center p-4"
    @click.self="store.cancel()"
    @keydown.esc="store.cancel()"
  >
    <div class="w-full max-w-sm rounded-2xl bg-white shadow-xl p-6">
      <h3 v-if="store.title" class="text-lg font-semibold mb-1">{{ store.title }}</h3>
      <p v-if="store.message" class="text-sm text-neutral-600 mb-5">{{ store.message }}</p>
      <div class="flex justify-end gap-2">
        <button
          class="rounded-lg border px-4 py-2 text-sm hover:bg-neutral-50"
          @click="store.cancel()"
        >{{ store.cancelText }}</button>
        <button
          ref="confirmBtn"
          class="rounded-lg px-4 py-2 text-sm font-medium text-white"
          :class="store.tone === 'danger' ? 'bg-red-600 hover:bg-red-700' : 'bg-neutral-900 hover:bg-neutral-700'"
          @click="store.confirm()"
        >{{ store.confirmText }}</button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch, nextTick } from "vue";
import { useConfirmStore } from "@/stores/confirm";

const store = useConfirmStore();
const confirmBtn = ref<HTMLButtonElement | null>(null);

// Focus the confirm button when the dialog opens (Enter confirms, Esc cancels).
watch(
  () => store.open,
  async (open) => {
    if (open) {
      await nextTick();
      confirmBtn.value?.focus();
    }
  },
);
</script>
