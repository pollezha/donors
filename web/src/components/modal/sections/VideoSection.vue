<template>
  <section class="border-b border-neutral-200 py-4" v-if="donor.videoUrl || editing">
    <h3 class="text-xs font-semibold uppercase tracking-wide text-neutral-500 mb-3">{{ t("modal.section.video") }}</h3>
    <div v-if="!editing && donor.videoUrl">
      <video :src="donor.videoUrl" controls class="w-full rounded-lg" />
    </div>
    <input v-else-if="editing" v-model="donor.videoUrl" type="url" placeholder="https://..." class="w-full rounded-lg border px-2 py-1 text-sm" />
  </section>
</template>
<script setup lang="ts">
import { useI18n } from "vue-i18n";
import type { CardDto } from "@/api/types";
defineProps<{ donor: CardDto; editing: boolean }>();
const { t } = useI18n();
</script>
