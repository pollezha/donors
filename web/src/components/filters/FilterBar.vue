<template>
  <div class="flex items-center gap-2 overflow-x-auto py-3 [-webkit-overflow-scrolling:touch] [scrollbar-width:thin]">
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
      :label="t('filter.blood')" :values="store.blood ?? []" :options="BLOOD_GROUPS"
      :label-fn="(k) => t(`blood.${k}`)"
      @update:values="(v) => (store.blood = v)"
    />
    <FilterPill
      :label="t('filter.eyes')" :values="store.eyes ?? []" :options="EYES" searchable
      :label-fn="(k) => t(`eyes.${k}`)"
      @update:values="(v) => (store.eyes = v)"
    />
    <FilterPill
      :label="t('filter.hair')" :values="store.hair ?? []" :options="HAIR" searchable
      :label-fn="(k) => t(`hair.${k}`)"
      @update:values="(v) => (store.hair = v)"
    />
    <FilterPill
      :label="t('filter.passport')" :values="store.passport ?? []" :options="PASSPORT" searchable
      :label-fn="(k) => t(`passport.${k}`)"
      @update:values="(v) => (store.passport = v)"
    />
    <FilterPill
      :label="t('filter.location')" :values="store.location ?? []" :options="LOCATIONS" searchable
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
import { AGE_GROUPS, HEIGHT_GROUPS } from "@/lib/groups";

defineProps<{ tagOptions: string[] }>();
const { t } = useI18n();
const store = useFiltersStore();

const BLOOD_GROUPS  = ["A(1)+", "A(2)+", "B(3)+", "AB(4)+", "A(1)-", "A(2)-", "B(3)-", "AB(4)-"];
const EYES          = ["Green", "Blue", "Brown", "Hazel", "Grey"];
const HAIR          = ["Blonde", "Brunette", "Black", "Red", "Brown"];
const PASSPORT      = ["Russia", "Ukraine", "Thailand", "China", "Vietnam", "Belarus", "Kazakhstan"];
const LOCATIONS     = ["Vietnam", "Thailand", "Russia", "China"];
</script>
