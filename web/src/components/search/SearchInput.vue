<template>
  <input
    v-model="local"
    type="search"
    :placeholder="t('filter.search')"
    class="w-full sm:w-72 rounded-lg border border-neutral-300 bg-white px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-neutral-900"
    @input="onInput"
  />
</template>

<script setup lang="ts">
import { ref, watch } from "vue";
import { useI18n } from "vue-i18n";
const props = defineProps<{ modelValue: string }>();
const emit = defineEmits<{ "update:modelValue": [v: string] }>();
const { t } = useI18n();
const local = ref(props.modelValue);
let timer: ReturnType<typeof setTimeout> | null = null;
function onInput() {
  if (timer) clearTimeout(timer);
  timer = setTimeout(() => emit("update:modelValue", local.value), 250);
}
watch(() => props.modelValue, (v) => { local.value = v; });
</script>
