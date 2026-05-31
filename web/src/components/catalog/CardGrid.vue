<template>
  <div v-if="loading" class="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-4">
    <CardSkeleton v-for="i in 6" :key="i" />
  </div>
  <EmptyCatalog v-else-if="cards.length === 0" :filtered="filtered" @reset="$emit('reset')" />
  <div v-else class="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-4">
    <DonorCard v-for="c in cards" :key="c.id" :card="c" />
  </div>
</template>

<script setup lang="ts">
import type { CardDto } from "@/api/types";
import DonorCard from "./DonorCard.vue";
import CardSkeleton from "./CardSkeleton.vue";
import EmptyCatalog from "./EmptyCatalog.vue";

defineProps<{ cards: CardDto[]; loading: boolean; filtered: boolean }>();
defineEmits<{ reset: [] }>();
</script>
