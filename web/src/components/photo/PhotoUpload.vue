<template>
  <div class="space-y-2">
    <div class="flex gap-2">
      <label class="cursor-pointer rounded-lg border border-neutral-300 px-3 py-1.5 text-sm hover:bg-neutral-100">
        Choose file
        <input type="file" accept="image/*" class="hidden" @change="onFile" />
      </label>
      <label class="cursor-pointer rounded-lg border border-neutral-300 px-3 py-1.5 text-sm hover:bg-neutral-100">
        📷 Camera
        <input type="file" accept="image/*" capture="environment" class="hidden" @change="onFile" />
      </label>
    </div>
    <p v-if="uploading" class="text-xs text-neutral-500">Uploading...</p>
    <p v-if="error" class="text-xs text-red-600">{{ error }}</p>
  </div>
</template>

<script setup lang="ts">
import { ref } from "vue";
import { uploadPhoto } from "@/api/photos";
import type { PhotoCategory, PhotoDto } from "@/api/types";

const props = defineProps<{ donorId: string; category: PhotoCategory; orderIndex: number }>();
const emit = defineEmits<{ uploaded: [p: PhotoDto] }>();
const uploading = ref(false);
const error = ref("");

async function onFile(e: Event) {
  const file = (e.target as HTMLInputElement).files?.[0];
  if (!file) return;
  uploading.value = true;
  error.value = "";
  try {
    const p = await uploadPhoto(props.donorId, file, props.category, props.orderIndex);
    emit("uploaded", p);
  } catch (e: any) {
    error.value = e?.message ?? "Upload failed";
  } finally {
    uploading.value = false;
    (e.target as HTMLInputElement).value = "";
  }
}
</script>
