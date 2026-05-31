<template>
  <div class="rounded-xl bg-white p-3 border">
    <div class="text-xs uppercase text-neutral-500">{{ label }}</div>
    <div class="font-semibold">{{ value }}</div>
  </div>
</template>

<script setup lang="ts">
defineProps<{ label: string; value: string }>();
</script>
