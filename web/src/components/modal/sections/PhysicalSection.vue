<template>
  <section class="border-b border-neutral-200 py-4">
    <h3 class="text-xs font-semibold uppercase tracking-wide text-neutral-500 mb-3">{{ t("modal.section.physical") }}</h3>
    <EditField label="Height" :model-value="donor.height" :editing="editing" kind="number" @update:model-value="donor.height = $event as any" />
    <EditField label="Blood" :model-value="donor.blood" :editing="editing" kind="select" :options="dict.bloodOptions" :label-fn="(id) => enumLabel('blood', dict.valueOf(id))" @update:model-value="donor.blood = $event as any" />
    <EditField label="Eyes" :model-value="donor.eyes" :editing="editing" kind="select" :options="dict.eyeOptions" :label-fn="(id) => enumLabel('eyes', dict.valueOf(id))" @update:model-value="donor.eyes = $event as any" />
    <EditField label="Hair" :model-value="donor.hair" :editing="editing" kind="select" :options="dict.hairOptions" :label-fn="(id) => enumLabel('hair', dict.valueOf(id))" @update:model-value="donor.hair = $event as any" />
    <EditField label="Passport" :model-value="donor.passport" :editing="editing" kind="select" :options="dict.passportOptions" :label-fn="(id) => enumLabel('passport', dict.valueOf(id))" @update:model-value="donor.passport = $event as any" />
    <EditField label="Location" :model-value="donor.location" :editing="editing" kind="select" :options="dict.locationOptions" :label-fn="(id) => dict.valueOf(id)" @update:model-value="donor.location = $event as any" />
  </section>
</template>
<script setup lang="ts">
import { useI18n } from "vue-i18n";
import type { CardDto } from "@/api/types";
import EditField from "../EditField.vue";
import { useDictionariesStore } from "@/stores/dictionaries";
import { enumLabel } from "@/lib/enum-labels";
defineProps<{ donor: CardDto; editing: boolean }>();
const { t } = useI18n();
const dict = useDictionariesStore();
</script>
