<template>
  <section class="border-b border-neutral-200 py-4">
    <h3 class="text-xs font-semibold uppercase tracking-wide text-neutral-500 mb-3">{{ t("modal.section.internal") }}</h3>
    <EditField label="Source" :model-value="donor.source" :editing="editing" @update:model-value="donor.source = $event as any" />
    <EditField label="Contacts" :model-value="donor.contacts" :editing="editing" kind="textarea" @update:model-value="donor.contacts = $event as any" />
    <EditField label="Notes" :model-value="donor.notes" :editing="editing" kind="textarea" @update:model-value="donor.notes = $event as any" />
    <EditField label="My notes" :model-value="donor.ownerNotes" :editing="editing" kind="textarea" @update:model-value="donor.ownerNotes = $event as any" />
  </section>
</template>
<script setup lang="ts">
import { useI18n } from "vue-i18n";
import type { CardDto } from "@/api/types";
import EditField from "../EditField.vue";
defineProps<{ donor: CardDto; editing: boolean }>();
const { t } = useI18n();
</script>
