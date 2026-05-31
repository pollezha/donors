<template>
  <div class="grid grid-cols-[120px_1fr] items-start gap-3 py-2">
    <div class="text-xs uppercase tracking-wide text-neutral-500 pt-2">{{ label }}</div>
    <div>
      <template v-if="!editing">
        <span class="text-sm">{{ displayValue }}</span>
      </template>
      <template v-else>
        <select v-if="kind === 'select'" :value="modelValue ?? ''" @change="emit('update:modelValue', ($event.target as HTMLSelectElement).value || null)"
          class="w-full rounded-lg border border-neutral-300 px-2 py-1.5 text-sm focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 transition-shadow">
          <option value="">—</option>
          <option v-for="o in options" :key="o" :value="o">{{ labelFn ? labelFn(o) : o }}</option>
        </select>
        <textarea v-else-if="kind === 'textarea'" :value="modelValue ?? ''"
          @input="emit('update:modelValue', ($event.target as HTMLTextAreaElement).value || null)"
          class="w-full rounded-lg border border-neutral-300 px-2 py-1.5 text-sm min-h-[6rem] focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 transition-shadow" />
        <input v-else :type="kind === 'number' ? 'number' : 'text'" :value="modelValue ?? ''"
          @input="emit('update:modelValue',
            kind === 'number'
              ? (Number(($event.target as HTMLInputElement).value) || null)
              : ($event.target as HTMLInputElement).value || null)"
          class="w-full rounded-lg border border-neutral-300 px-2 py-1.5 text-sm focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 transition-shadow" />
      </template>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from "vue";
const props = defineProps<{
  label: string;
  modelValue: string | number | null;
  editing: boolean;
  kind?: "text" | "number" | "textarea" | "select";
  options?: string[];
  labelFn?: (k: string) => string;
}>();
const emit = defineEmits<{ "update:modelValue": [v: string | number | null] }>();
const displayValue = computed(() => {
  if (props.modelValue === null || props.modelValue === undefined || props.modelValue === "") return "—";
  return props.labelFn ? props.labelFn(String(props.modelValue)) : String(props.modelValue);
});
</script>
