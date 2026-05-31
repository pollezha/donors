<template>
  <div class="p-5 overflow-y-auto lg:max-h-[80vh]">
    <InternalSection :donor="donor" :editing="editing" />
    <PhysicalSection :donor="donor" :editing="editing" />
    <MedicalSection :donor="donor" :editing="editing" />
    <TagsSection :donor="donor" :editing="editing" />
    <MoreInfoSection :donor="donor" :editing="editing" />
    <VideoSection :donor="donor" :editing="editing" />
    <GallerySection :donor="donor" :editing="editing" :photos="photos" @uploaded="$emit('photo-uploaded', $event)" />
    <ChildhoodSection :donor="donor" :editing="editing" :photos="photos" @uploaded="$emit('photo-uploaded', $event)" />
  </div>
</template>
<script setup lang="ts">
import type { CardDto, PhotoDto } from "@/api/types";
import InternalSection from "./sections/InternalSection.vue";
import PhysicalSection from "./sections/PhysicalSection.vue";
import MedicalSection from "./sections/MedicalSection.vue";
import TagsSection from "./sections/TagsSection.vue";
import MoreInfoSection from "./sections/MoreInfoSection.vue";
import VideoSection from "./sections/VideoSection.vue";
import GallerySection from "./sections/GallerySection.vue";
import ChildhoodSection from "./sections/ChildhoodSection.vue";
defineProps<{ donor: CardDto; editing: boolean; photos: PhotoDto[] }>();
defineEmits<{ "photo-uploaded": [p: PhotoDto] }>();
</script>
