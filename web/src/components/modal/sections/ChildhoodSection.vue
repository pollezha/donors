<template>
  <section class="border-b border-neutral-200 py-4" v-if="childhood.length > 0 || editing">
    <h3 class="font-semibold mb-2">{{ t("modal.section.childhood") }}</h3>
    <PhotoGallery :photos="childhood" />
    <PhotoUpload v-if="editing" :donor-id="donor.id || 'new'" category="Childhood" :order-index="childhood.length" class="mt-3" @uploaded="$emit('uploaded', $event)" />
  </section>
</template>
<script setup lang="ts">
import { computed } from "vue";
import { useI18n } from "vue-i18n";
import type { CardDto, PhotoDto } from "@/api/types";
import PhotoGallery from "@/components/photo/PhotoGallery.vue";
import PhotoUpload from "@/components/photo/PhotoUpload.vue";
const props = defineProps<{ donor: CardDto; editing: boolean; photos: PhotoDto[] }>();
defineEmits<{ uploaded: [p: PhotoDto] }>();
const { t } = useI18n();
const childhood = computed(() => props.photos.filter(p => p.category === "Childhood"));
</script>
