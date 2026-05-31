<template>
  <p class="text-xs text-neutral-400 text-center py-2 leading-relaxed">
    {{ t("app.author") }}: WeChat polezhaevalera ·
    Telegram
    <a
      href="https://t.me/callmevallery"
      target="_blank"
      rel="noopener"
      class="hover:underline focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 rounded"
    >@callmevallery</a>
  </p>
</template>

<script setup lang="ts">
import { useI18n } from "vue-i18n";
const { t } = useI18n();
</script>
