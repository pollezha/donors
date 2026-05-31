<template>
  <div class="fixed inset-0 bg-black/50 z-40 grid place-items-center" @click.self="$emit('close')">
    <div class="bg-white rounded-2xl p-8 max-w-md">
      <p>Donor modal placeholder, id={{ id }}</p>
      <button class="mt-3 underline" @click="$emit('close')">Close</button>
    </div>
  </div>
</template>
<script setup lang="ts">
defineProps<{ id: string }>();
defineEmits<{ close: [] }>();
</script>
