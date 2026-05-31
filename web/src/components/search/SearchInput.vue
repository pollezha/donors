<template>
  <form class="flex items-center gap-2" @submit.prevent="submit">
    <input
      v-model="local"
      type="search"
      :placeholder="t('filter.search')"
      class="w-full rounded-xl border border-neutral-300 bg-white px-4 py-2.5 text-base focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1"
      @search="submit"
    />
    <button
      type="submit"
      class="shrink-0 rounded-xl bg-neutral-900 text-white px-4 py-2.5 text-sm font-medium hover:bg-neutral-800 transition-colors focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 min-h-[44px] whitespace-nowrap"
      :aria-label="t('filter.search')"
    >
      🔍 {{ t("filter.search") }}
    </button>
  </form>
</template>

<script setup lang="ts">
import { ref, watch } from "vue";
import { useI18n } from "vue-i18n";
const props = defineProps<{ modelValue: string }>();
const emit = defineEmits<{ "update:modelValue": [v: string] }>();
const { t } = useI18n();

// Local draft; only pushed to the bound value (and thus the API) on submit
// (button click, Enter, or the native search-clear event) — not on every keystroke.
const local = ref(props.modelValue);
watch(() => props.modelValue, (v) => { local.value = v; });

function submit() {
  emit("update:modelValue", local.value);
}
</script>
