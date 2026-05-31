<template>
  <div class="py-16 text-center text-neutral-500">
    <p class="text-lg">{{ filtered ? t("common.emptyFilters") : t("common.empty") }}</p>
    <button
      v-if="filtered"
      class="mt-3 rounded-full border border-neutral-300 px-3 py-1.5 text-sm hover:bg-neutral-100"
      @click="$emit('reset')"
    >
      ✕ {{ t("filter.reset") }}
    </button>
  </div>
</template>

<script setup lang="ts">
import { useI18n } from "vue-i18n";
defineProps<{ filtered: boolean }>();
defineEmits<{ reset: [] }>();
const { t } = useI18n();
</script>
