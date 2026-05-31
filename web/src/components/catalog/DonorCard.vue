<template>
  <RouterLink :to="{ query: { ...currentQuery, donor: card.id } }"
    class="group block rounded-2xl overflow-hidden bg-white shadow-card hover:-translate-y-0.5 hover:shadow-md transition-all duration-200 border border-neutral-200 focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1">
    <div class="relative aspect-[4/3] bg-neutral-200 overflow-hidden">
      <AuthedImage
        v-if="mainPhotoUrl"
        :src="mainPhotoUrl" :alt="card.name"
        class="absolute inset-0 w-full h-full object-cover transition-transform duration-300 group-hover:scale-105"
      />
      <div v-else class="absolute inset-0 grid place-items-center text-neutral-400 text-sm">no photo</div>
      <!-- gradient -->
      <div class="absolute inset-0 bg-gradient-to-t from-black/70 via-transparent to-transparent" />
      <!-- nationality top-left -->
      <div v-if="card.passport"
        class="absolute top-3 left-3 inline-flex items-center gap-1 rounded-full bg-white/30 backdrop-blur px-2 py-1 text-xs text-white">
        <span>{{ flag }}</span><span class="font-medium uppercase">{{ ccShort }}</span>
      </div>
      <!-- name + gender + age overlay -->
      <div class="absolute bottom-3 left-4 right-4 text-white font-semibold tracking-wide text-base sm:text-lg">
        {{ card.name }} · {{ genderGlyph }} · {{ card.age ?? "—" }}
      </div>
    </div>

    <div class="px-3 py-3 flex flex-wrap gap-2">
      <Pill v-if="card.height" class="tabular-nums">{{ card.height }} cm</Pill>
      <Pill v-if="card.blood">{{ enumLabel('blood', dict.valueOf(card.blood)) }}</Pill>
      <Pill v-if="card.eyes">{{ enumLabel('eyes', dict.valueOf(card.eyes)) }}</Pill>
      <Pill v-if="card.hair">{{ enumLabel('hair', dict.valueOf(card.hair)) }}</Pill>
    </div>

    <div class="px-3 py-2 border-t border-neutral-200 flex items-center justify-between gap-2">
      <span class="text-sm text-neutral-600 truncate">📍 {{ dict.valueOf(card.location) || "—" }}</span>
      <span class="text-xl font-bold text-emerald-600 whitespace-nowrap tabular-nums">{{ card.price || "—" }}</span>
    </div>
  </RouterLink>
</template>

<script setup lang="ts">
import { computed } from "vue";
import { useRoute } from "vue-router";
import type { CardDto } from "@/api/types";
import { useDictionariesStore } from "@/stores/dictionaries";
import { enumLabel } from "@/lib/enum-labels";
import { photoContentUrl } from "@/api/photos";
import Pill from "@/components/ui/Pill.vue";
import AuthedImage from "@/components/ui/AuthedImage.vue";

const props = defineProps<{ card: CardDto }>();
const route = useRoute();
const dict = useDictionariesStore();
const currentQuery = computed(() => ({ ...route.query }));
const flag = computed(() => dict.flagFor(props.card.passport));
const ccShort = computed(() => (dict.codeOf(props.card.passport) ?? "").toUpperCase());
const genderGlyph = computed(() =>
  props.card.gender === "Male" ? "♂" : props.card.gender === "Female" ? "♀" : "?");
const mainPhotoUrl = computed(() => props.card.photoIds[0] ? photoContentUrl(props.card.photoIds[0]) : null);
</script>
