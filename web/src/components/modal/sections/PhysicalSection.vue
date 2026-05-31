<template>
  <section class="border-b border-neutral-200 py-4">
    <h3 class="text-xs font-semibold uppercase tracking-wide text-neutral-500 mb-3">{{ t("modal.section.physical") }}</h3>
    <EditField label="Height" :model-value="donor.height" :editing="editing" kind="number" @update:model-value="donor.height = $event as any" />
    <EditField label="Blood" :model-value="donor.blood" :editing="editing" kind="select" :options="BLOOD" :label-fn="(k) => t(`blood.${k}`)" @update:model-value="donor.blood = $event as any" />
    <EditField label="Eyes" :model-value="donor.eyes" :editing="editing" kind="select" :options="EYES" :label-fn="(k) => t(`eyes.${k}`)" @update:model-value="donor.eyes = $event as any" />
    <EditField label="Hair" :model-value="donor.hair" :editing="editing" kind="select" :options="HAIR" :label-fn="(k) => t(`hair.${k}`)" @update:model-value="donor.hair = $event as any" />
    <EditField label="Passport" :model-value="donor.passport" :editing="editing" kind="select" :options="PASSPORT" :label-fn="(k) => t(`passport.${k}`)" @update:model-value="donor.passport = $event as any" />
    <EditField label="Location" :model-value="donor.location" :editing="editing" @update:model-value="donor.location = $event as any" />
  </section>
</template>
<script setup lang="ts">
import { useI18n } from "vue-i18n";
import type { CardDto } from "@/api/types";
import EditField from "../EditField.vue";
defineProps<{ donor: CardDto; editing: boolean }>();
const { t } = useI18n();
const BLOOD = ["A(1)+","A(2)+","B(3)+","AB(4)+","A(1)-","A(2)-","B(3)-","AB(4)-"];
const EYES = ["Green","Blue","Brown","Hazel","Grey"];
const HAIR = ["Blonde","Brunette","Black","Red","Brown"];
const PASSPORT = ["Russia","Ukraine","Thailand","China","Vietnam","Belarus","Kazakhstan"];
</script>
