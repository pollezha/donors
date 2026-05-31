<template>
  <div class="flex items-center gap-2 overflow-x-auto py-3 pr-2 [-webkit-overflow-scrolling:touch] [scrollbar-width:thin]">
    <!-- DonorType (single-select shown via two checkable options) -->
    <FilterPill
      :label="t('filter.donorType')"
      :values="store.donorType ? [store.donorType] : []"
      :options="['Sperm', 'Egg']"
      :label-fn="(k) => t(`donorType.${k}`)"
      @update:values="(v) => (store.donorType = v[v.length - 1] ?? null)"
    />
    <FilterPill
      :label="t('filter.age')" :values="store.ageGroups ?? []" :options="AGE_GROUPS"
      @update:values="(v) => (store.ageGroups = v)"
    />
    <FilterPill
      :label="t('filter.height')" :values="store.heightGroups ?? []" :options="HEIGHT_GROUPS"
      @update:values="(v) => (store.heightGroups = v)"
    />
    <FilterPill
      :label="t('filter.blood')" :values="store.blood ?? []" :options="dict.bloodOptions"
      :label-fn="(id) => enumLabel('blood', dict.valueOf(id))"
      @update:values="(v) => (store.blood = v)"
    />
    <FilterPill
      :label="t('filter.eyes')" :values="store.eyes ?? []" :options="dict.eyeOptions" searchable
      :label-fn="(id) => enumLabel('eyes', dict.valueOf(id))"
      @update:values="(v) => (store.eyes = v)"
    />
    <FilterPill
      :label="t('filter.hair')" :values="store.hair ?? []" :options="dict.hairOptions" searchable
      :label-fn="(id) => enumLabel('hair', dict.valueOf(id))"
      @update:values="(v) => (store.hair = v)"
    />
    <FilterPill
      :label="t('filter.passport')" :values="store.passport ?? []" :options="dict.passportOptions" searchable
      :label-fn="(id) => enumLabel('passport', dict.valueOf(id))"
      @update:values="(v) => (store.passport = v)"
    />
    <FilterPill
      :label="t('filter.location')" :values="store.location ?? []" :options="dict.locationOptions" searchable
      :label-fn="(id) => dict.valueOf(id)"
      @update:values="(v) => (store.location = v)"
    />
    <FilterPill
      :label="t('filter.tags')" :values="store.tags ?? []" :options="tagOptions" searchable
      @update:values="(v) => (store.tags = v)"
    />

    <button
      v-if="store.hasActive"
      class="whitespace-nowrap rounded-full px-3 py-2 border border-neutral-300 bg-white text-sm text-neutral-700 hover:bg-neutral-50 transition-colors focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 min-h-[40px]"
      @click="store.reset()"
    >
      ✕ {{ t("filter.reset") }}
    </button>
  </div>
</template>

<script setup lang="ts">
import { useI18n } from "vue-i18n";
import FilterPill from "./FilterPill.vue";
import { useFiltersStore } from "@/stores/filters";
import { useDictionariesStore } from "@/stores/dictionaries";
import { AGE_GROUPS, HEIGHT_GROUPS } from "@/lib/groups";
import { enumLabel } from "@/lib/enum-labels";

defineProps<{ tagOptions: string[] }>();
const { t } = useI18n();
const store = useFiltersStore();
const dict = useDictionariesStore();
</script>
