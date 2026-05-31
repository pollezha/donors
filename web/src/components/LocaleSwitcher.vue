<template>
  <select
    v-model="current"
    class="rounded-lg border border-neutral-300 bg-white px-2 py-1 text-sm"
    @change="onChange"
  >
    <option v-for="l in SUPPORTED_LOCALES" :key="l" :value="l">{{ l.toUpperCase() }}</option>
  </select>
</template>

<script setup lang="ts">
import { ref } from "vue";
import { useI18n } from "vue-i18n";
import { SUPPORTED_LOCALES, setLocale, type LocaleCode } from "@/i18n";
const { locale } = useI18n();
const current = ref<LocaleCode>(locale.value as LocaleCode);
function onChange() { setLocale(current.value); }
</script>
