<template>
  <div class="p-5 overflow-y-auto lg:max-h-[80vh]">
    <MainInfoSection :donor="donor" :editing="editing" />
    <InternalSection :donor="donor" :editing="editing" />
    <PhysicalSection :donor="donor" :editing="editing" />
    <MedicalSection :donor="donor" :editing="editing" />
    <TagsSection :donor="donor" :editing="editing" />
    <MoreInfoSection :donor="donor" :editing="editing" />
    <VideoSection :donor="donor" :editing="editing" />
    <GallerySection
      :donor="donor"
      :editing="editing"
      :items="galleryItems"
      @add-photo="$emit('add-photo', $event)"
      @remove-photo="$emit('remove-photo', $event)"
    />
    <ChildhoodSection
      :donor="donor"
      :editing="editing"
      :items="childhoodItems"
      @add-photo="$emit('add-photo', $event)"
      @remove-photo="$emit('remove-photo', $event)"
    />
  </div>
</template>
<script setup lang="ts">
import type { CardDto, PhotoCategory } from "@/api/types";
import type { NormalizedItem } from "./DonorModal.vue";
import MainInfoSection from "./sections/MainInfoSection.vue";
import InternalSection from "./sections/InternalSection.vue";
import PhysicalSection from "./sections/PhysicalSection.vue";
import MedicalSection from "./sections/MedicalSection.vue";
import TagsSection from "./sections/TagsSection.vue";
import MoreInfoSection from "./sections/MoreInfoSection.vue";
import VideoSection from "./sections/VideoSection.vue";
import GallerySection from "./sections/GallerySection.vue";
import ChildhoodSection from "./sections/ChildhoodSection.vue";

defineProps<{
  donor: CardDto;
  editing: boolean;
  galleryItems: NormalizedItem[];
  childhoodItems: NormalizedItem[];
}>();
defineEmits<{
  "add-photo": [{ category: PhotoCategory; file: File }];
  "remove-photo": [key: string];
}>();
</script>
