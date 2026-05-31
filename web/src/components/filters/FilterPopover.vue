<template>
  <PopoverRoot v-model:open="open">
    <PopoverTrigger as="button" :class="triggerClass">
      <slot name="trigger" />
    </PopoverTrigger>
    <PopoverPortal>
      <PopoverContent
        side="bottom" align="start" :side-offset="6"
        class="z-40 min-w-[14rem] max-h-80 overflow-y-auto rounded-xl border bg-white shadow-lg p-2"
      >
        <input
          v-if="searchable" v-model="query" type="search" placeholder="Search…"
          class="w-full mb-2 rounded-lg border border-neutral-200 px-2 py-1 text-sm focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1"
        />
        <ul class="space-y-1">
          <li v-for="opt in filtered" :key="opt">
            <label class="flex items-center gap-2 px-2 py-1 rounded hover:bg-neutral-100 cursor-pointer">
              <input
                type="checkbox" :checked="modelValue.includes(opt)"
                @change="toggle(opt)"
              />
              <span class="text-sm">{{ labelFn ? labelFn(opt) : opt }}</span>
            </label>
          </li>
          <li v-if="filtered.length === 0" class="text-xs text-neutral-500 px-2 py-1">—</li>
        </ul>
      </PopoverContent>
    </PopoverPortal>
  </PopoverRoot>
</template>

<script setup lang="ts">
import { computed, ref } from "vue";
import { PopoverRoot, PopoverTrigger, PopoverPortal, PopoverContent } from "reka-ui";
const props = defineProps<{
  modelValue: string[];
  options: string[];
  searchable?: boolean;
  labelFn?: (key: string) => string;
  triggerClass?: string;
}>();
const emit = defineEmits<{ "update:modelValue": [v: string[]] }>();
const open = ref(false);
const query = ref("");
const filtered = computed(() =>
  query.value
    ? props.options.filter((o) => (props.labelFn ? props.labelFn(o) : o).toLowerCase().includes(query.value.toLowerCase()))
    : props.options,
);
function toggle(opt: string) {
  const next = props.modelValue.includes(opt)
    ? props.modelValue.filter((x) => x !== opt)
    : [...props.modelValue, opt];
  emit("update:modelValue", next);
}
</script>
