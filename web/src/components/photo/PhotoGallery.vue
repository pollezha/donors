<template>
  <div class="grid grid-cols-4 gap-2">
    <button
      v-for="(p, idx) in photos" :key="p.id"
      class="aspect-square overflow-hidden rounded-lg bg-neutral-200"
      @click="active = idx"
    >
      <AuthedImage :src="photoContentUrl(p.id)" :alt="`photo ${idx+1}`" class="w-full h-full object-cover" />
    </button>
  </div>
  <!-- lightbox -->
  <div v-if="active !== null" class="fixed inset-0 z-50 bg-black/90 grid place-items-center" @click="active = null">
    <AuthedImage :src="photoContentUrl(photos[active].id)" class="max-w-[90vw] max-h-[90vh] object-contain" />
  </div>
</template>

<script setup lang="ts">
import { ref } from "vue";
import type { PhotoDto } from "@/api/types";
import { photoContentUrl } from "@/api/photos";
import AuthedImage from "@/components/ui/AuthedImage.vue";

defineProps<{ photos: PhotoDto[] }>();
const active = ref<number | null>(null);
</script>
