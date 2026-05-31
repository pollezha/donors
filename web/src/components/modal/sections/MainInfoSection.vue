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
    <!-- Type follows gender (Male = Sperm, Female = Egg) -->
    <div class="grid grid-cols-[120px_1fr] items-start gap-3 py-2">
      <div class="text-xs uppercase tracking-wide text-neutral-500 pt-2">{{ t('card.type') }}</div>
      <div class="pt-2 text-sm text-neutral-700">
        {{ t(`donorType.${computeDonorType(donor.gender) ?? donor.donorType}`) }}
        <span class="ml-1 text-xs text-neutral-400">({{ t('common.auto') }})</span>
      </div>
    </div>
    <!-- Age group / Height group are derived from Age / Height (computed on save) -->
    <div class="grid grid-cols-[120px_1fr] items-start gap-3 py-2">
      <div class="text-xs uppercase tracking-wide text-neutral-500 pt-2">{{ t('card.ageGroup') }}</div>
      <div class="pt-2 text-sm text-neutral-700">
        {{ computeAgeGroup(donor.age) ?? "—" }}
        <span class="ml-1 text-xs text-neutral-400">({{ t('common.auto') }})</span>
      </div>
    </div>
    <div class="grid grid-cols-[120px_1fr] items-start gap-3 py-2">
      <div class="text-xs uppercase tracking-wide text-neutral-500 pt-2">{{ t('card.heightGroup') }}</div>
      <div class="pt-2 text-sm text-neutral-700">
        {{ computeHeightGroup(donor.height) ?? "—" }}
        <span class="ml-1 text-xs text-neutral-400">({{ t('common.auto') }})</span>
      </div>
    </div>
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
import { computeAgeGroup, computeHeightGroup, computeDonorType } from "@/lib/groups";

defineProps<{ donor: CardDto; editing: boolean }>();
const { t } = useI18n();

const GENDERS = ["Male", "Female"];
</script>
