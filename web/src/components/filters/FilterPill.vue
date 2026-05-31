<template>
  <FilterPopover
    :model-value="values" :options="options" :searchable="searchable" :label-fn="labelFn"
    @update:model-value="$emit('update:values', $event)"
    :trigger-class="pillClass"
  >
    <template #trigger>
      <span class="flex items-center gap-1.5 text-sm">
        {{ label }}
        <span v-if="values.length > 0"
          class="inline-flex items-center justify-center min-w-[1.25rem] h-5 rounded-full bg-white text-neutral-900 text-xs font-medium px-1">
          {{ values.length }}
        </span>
      </span>
    </template>
  </FilterPopover>
</template>

<script setup lang="ts">
import { computed } from "vue";
import FilterPopover from "./FilterPopover.vue";
const props = defineProps<{
  label: string;
  values: string[];
  options: string[];
  searchable?: boolean;
  labelFn?: (k: string) => string;
}>();
defineEmits<{ "update:values": [v: string[]] }>();
const pillClass = computed(() =>
  `whitespace-nowrap rounded-full px-3 py-2 text-sm border transition-colors focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 min-h-[40px] inline-flex items-center ${
    props.values.length > 0
      ? "bg-neutral-900 text-white border-neutral-900 hover:bg-neutral-800"
      : "bg-white text-neutral-800 border-neutral-300 hover:bg-neutral-50"
  }`,
);
</script>
