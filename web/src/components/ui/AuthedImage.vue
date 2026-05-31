<template>
  <img v-if="objectUrl" :src="objectUrl" :alt="alt" v-bind="$attrs" />
  <div v-else v-bind="$attrs" />
</template>

<script setup lang="ts">
import { ref, watch, onMounted, onBeforeUnmount } from "vue";
import { api } from "@/api/client";

defineOptions({ inheritAttrs: false });

const props = defineProps<{ src: string; alt?: string }>();

const objectUrl = ref<string | null>(null);

function revoke() {
  if (objectUrl.value) {
    URL.revokeObjectURL(objectUrl.value);
    objectUrl.value = null;
  }
}

async function load(src: string) {
  revoke();
  if (!src) return;
  try {
    const r = await api.get<Blob>(src, { responseType: "blob", baseURL: "" });
    objectUrl.value = URL.createObjectURL(r.data);
  } catch {
    // leave objectUrl null — show placeholder div
  }
}

onMounted(() => load(props.src));
watch(() => props.src, (src) => load(src));
onBeforeUnmount(() => revoke());
</script>
