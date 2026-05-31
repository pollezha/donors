<template>
  <section v-if="editing" class="border-b border-neutral-200 py-4">
    <h3 class="font-semibold mb-2">{{ t("modal.section.main") }}</h3>
    <EditField :label="t('card.name')" :model-value="donor.name" :editing="editing" kind="text"
      @update:model-value="donor.name = ($event as string | null) ?? ''" />
    <EditField :label="t('card.gender')" :model-value="donor.gender" :editing="editing" kind="select"
      :options="GENDERS" :label-fn="(k) => t(`gender.${k}`)"
      @update:model-value="donor.gender = $event as any" />
    <EditField :label="t('card.age')" :model-value="donor.age" :editing="editing" kind="number"
      @update:model-value="donor.age = $event as any" />
    <EditField :label="t('card.type')" :model-value="donor.donorType" :editing="editing" kind="select"
      :options="DONOR_TYPES" :label-fn="(k) => t(`donorType.${k}`)"
      @update:model-value="donor.donorType = ($event || donor.donorType) as any" />
    <EditField :label="t('card.ageGroup')" :model-value="donor.ageGroup" :editing="editing" kind="text"
      @update:model-value="donor.ageGroup = $event as any" />
    <EditField :label="t('card.heightGroup')" :model-value="donor.heightGroup" :editing="editing" kind="text"
      @update:model-value="donor.heightGroup = $event as any" />
    <EditField :label="t('card.extId')" :model-value="donor.externalId" :editing="editing" kind="number"
      @update:model-value="donor.externalId = $event as any" />
    <EditField :label="t('card.price')" :model-value="donor.price" :editing="editing" kind="text"
      @update:model-value="donor.price = $event as any" />
  </section>
</template>

<script setup lang="ts">
import { useI18n } from "vue-i18n";
import type { CardDto } from "@/api/types";
import EditField from "../EditField.vue";

defineProps<{ donor: CardDto; editing: boolean }>();
const { t } = useI18n();

const GENDERS = ["Male", "Female"];
const DONOR_TYPES = ["Sperm", "Egg"];
</script>
