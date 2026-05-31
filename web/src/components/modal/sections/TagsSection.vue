<template>
  <section class="border-b border-neutral-200 py-4">
    <h3 class="font-semibold mb-2">{{ t("modal.section.tags") }}</h3>
    <div v-if="!editing" class="flex flex-wrap gap-2">
      <span v-for="tag in donor.tags" :key="tag"
        class="rounded-full border border-neutral-300 px-3 py-1 text-xs">{{ tag }}</span>
      <span v-if="donor.tags.length === 0" class="text-sm text-neutral-400">—</span>
    </div>
    <input v-else type="text" :value="donor.tags.join(', ')"
      @change="donor.tags = ($event.target as HTMLInputElement).value.split(',').map(s => s.trim()).filter(Boolean)"
      class="w-full rounded-lg border px-2 py-1 text-sm" placeholder="tag1, tag2" />
  </section>
</template>
<script setup lang="ts">
import { useI18n } from "vue-i18n";
import type { CardDto } from "@/api/types";
defineProps<{ donor: CardDto; editing: boolean }>();
const { t } = useI18n();
</script>
