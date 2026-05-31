<template>
  <div class="grid grid-cols-4 gap-2">
    <!-- Existing items -->
    <div
      v-for="item in items"
      :key="item.key"
      class="relative aspect-square overflow-hidden rounded-lg bg-neutral-200"
    >
      <!-- Click to open lightbox only when not editing -->
      <button
        v-if="!editing"
        class="absolute inset-0 w-full h-full"
        @click="openLightbox(item)"
      >
        <AuthedImage
          v-if="item.photoId"
          :src="photoContentUrl(item.photoId)"
          :alt="item.key"
          class="w-full h-full object-cover"
        />
        <img
          v-else-if="item.localUrl"
          :src="item.localUrl"
          :alt="item.key"
          class="w-full h-full object-cover"
        />
      </button>
      <!-- Non-interactive display when editing -->
      <template v-else>
        <AuthedImage
          v-if="item.photoId"
          :src="photoContentUrl(item.photoId)"
          :alt="item.key"
          class="w-full h-full object-cover"
        />
        <img
          v-else-if="item.localUrl"
          :src="item.localUrl"
          :alt="item.key"
          class="w-full h-full object-cover"
        />
      </template>

      <!-- Remove button when editing -->
      <button
        v-if="editing"
        class="absolute top-1 right-1 w-5 h-5 rounded-full bg-black/60 text-white text-xs leading-none flex items-center justify-center hover:bg-red-600 transition"
        @click="$emit('remove', item.key)"
        aria-label="Remove"
      >×</button>
    </div>

    <!-- Add tile when editing -->
    <label
      v-if="editing"
      class="aspect-square rounded-lg border-2 border-dashed border-neutral-300 flex items-center justify-center cursor-pointer hover:border-neutral-500 hover:bg-neutral-50 transition"
    >
      <input type="file" accept="image/*" class="hidden" @change="onAddFile" />
      <span class="text-2xl text-neutral-400">+</span>
    </label>
  </div>

  <!-- Lightbox -->
  <div
    v-if="lightboxItem !== null"
    class="fixed inset-0 z-50 bg-black/90 grid place-items-center"
    @click="lightboxItem = null"
  >
    <AuthedImage
      v-if="lightboxItem.photoId"
      :src="photoContentUrl(lightboxItem.photoId)"
      class="max-w-[90vw] max-h-[90vh] object-contain"
    />
    <img
      v-else-if="lightboxItem.localUrl"
      :src="lightboxItem.localUrl"
      class="max-w-[90vw] max-h-[90vh] object-contain"
    />
  </div>
</template>

<script setup lang="ts">
import { ref } from "vue";
import type { NormalizedItem } from "@/components/modal/DonorModal.vue";
import { photoContentUrl } from "@/api/photos";
import AuthedImage from "@/components/ui/AuthedImage.vue";

defineProps<{ items: NormalizedItem[]; editing: boolean }>();
const emit = defineEmits<{ remove: [key: string]; add: [file: File] }>();

const lightboxItem = ref<NormalizedItem | null>(null);

function openLightbox(item: NormalizedItem) {
  lightboxItem.value = item;
}

function onAddFile(e: Event) {
  const file = (e.target as HTMLInputElement).files?.[0];
  if (!file) return;
  emit("add", file);
  (e.target as HTMLInputElement).value = "";
}
</script>
