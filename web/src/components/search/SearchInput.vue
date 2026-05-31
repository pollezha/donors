<template>
  <input
    v-model="local"
    type="search"
    :placeholder="t('filter.search')"
    class="w-full rounded-xl border border-neutral-300 bg-white px-4 py-2.5 text-base focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1"
    @keyup.enter="submit"
    @blur="submit"
    @search="submit"
  />
</template>

<script setup lang="ts">
import { ref, watch } from "vue";
import { useI18n } from "vue-i18n";
const props = defineProps<{ modelValue: string }>();
const emit = defineEmits<{ "update:modelValue": [v: string] }>();
const { t } = useI18n();

// Local draft; committed to the bound value (and thus the API) only on Enter,
// blur (focus loss), or the native search event (mobile "Search"/clear) — and only
// when the term actually changed, so we never re-query the DB needlessly.
const local = ref(props.modelValue);
watch(() => props.modelValue, (v) => { local.value = v; });

function submit() {
  if (local.value !== props.modelValue) emit("update:modelValue", local.value);
}
</script>
