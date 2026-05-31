<template>
  <div class="rounded-2xl overflow-hidden border border-neutral-200 bg-white">
    <div class="aspect-[4/3] bg-neutral-200 animate-pulse" />
    <div class="p-3 space-y-2">
      <div class="flex gap-2">
        <div v-for="i in 4" :key="i" class="h-5 w-12 rounded-full bg-neutral-200 animate-pulse" />
      </div>
    </div>
  </div>
</template>
