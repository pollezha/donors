<template>
  <section class="border-b border-neutral-200 py-4" :class="muted ? 'opacity-50' : ''">
    <h3 class="text-xs font-semibold uppercase tracking-wide text-neutral-500 mb-3">{{ t("modal.section.medical") }}</h3>
    <EditField label="AMH" :model-value="donor.amh" :editing="editing" @update:model-value="donor.amh = $event as any" />
    <EditField label="Eggs" :model-value="donor.eggs" :editing="editing" @update:model-value="donor.eggs = $event as any" />
    <EditField label="Analysis" :model-value="donor.analysis" :editing="editing" kind="textarea" @update:model-value="donor.analysis = $event as any" />
  </section>
</template>
<script setup lang="ts">
import { computed } from "vue";
import { useI18n } from "vue-i18n";
import type { CardDto } from "@/api/types";
import EditField from "../EditField.vue";
const props = defineProps<{ donor: CardDto; editing: boolean }>();
const { t } = useI18n();
const muted = computed(() => !props.editing && props.donor.donorType === "Sperm");
</script>
