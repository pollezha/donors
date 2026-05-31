<template>
  <input
    v-model="local"
    type="search"
    :placeholder="t('filter.search')"
    class="w-full rounded-xl border border-neutral-300 bg-white px-4 py-2.5 text-base focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1"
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
