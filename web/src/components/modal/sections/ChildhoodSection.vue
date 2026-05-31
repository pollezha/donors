<template>
  <section class="border-b border-neutral-200 py-4" v-if="items.length > 0 || editing">
    <h3 class="text-xs font-semibold uppercase tracking-wide text-neutral-500 mb-3">{{ t("modal.section.childhood") }}</h3>
    <PhotoGallery
      :items="items"
      :editing="editing"
      @add="(file) => $emit('add-photo', { category: 'Childhood', file })"
      @remove="(key) => $emit('remove-photo', key)"
    />
  </section>
</template>
<script setup lang="ts">
import { useI18n } from "vue-i18n";
import type { CardDto, PhotoCategory } from "@/api/types";
import type { NormalizedItem } from "@/components/modal/DonorModal.vue";
import PhotoGallery from "@/components/photo/PhotoGallery.vue";

defineProps<{ donor: CardDto; editing: boolean; items: NormalizedItem[] }>();
defineEmits<{
  "add-photo": [{ category: PhotoCategory; file: File }];
  "remove-photo": [key: string];
}>();
const { t } = useI18n();
</script>
