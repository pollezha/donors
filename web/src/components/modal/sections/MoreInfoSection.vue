<template>
  <section class="border-b border-neutral-200 py-4">
    <h3 class="text-xs font-semibold uppercase tracking-wide text-neutral-500 mb-3">{{ t("modal.section.moreInfo") }}</h3>
    <div v-if="!editing" class="rounded-lg bg-neutral-50 p-3 text-sm whitespace-pre-wrap">{{ donor.moreInformation || "—" }}</div>
    <textarea v-else v-model="donor.moreInformation" class="w-full rounded-lg border px-2 py-1 text-sm min-h-[8rem]" />
  </section>
</template>
<script setup lang="ts">
import { useI18n } from "vue-i18n";
import type { CardDto } from "@/api/types";
defineProps<{ donor: CardDto; editing: boolean }>();
const { t } = useI18n();
</script>
