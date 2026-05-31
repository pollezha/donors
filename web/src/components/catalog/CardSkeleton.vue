<template>
  <div class="rounded-2xl overflow-hidden border border-neutral-200 bg-white shadow-card">
    <div class="aspect-[4/3] bg-neutral-200 animate-pulse" />
    <div class="p-3 space-y-2">
      <div class="flex gap-2">
        <div v-for="i in 4" :key="i" class="h-5 w-12 rounded-full bg-neutral-200 animate-pulse" />
      </div>
      <div class="h-4 w-1/2 rounded bg-neutral-200 animate-pulse" />
    </div>
  </div>
</template>
