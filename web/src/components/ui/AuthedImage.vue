<template>
  <template v-if="objectUrl">
    <!-- blur-fill: show the whole photo (object-contain) over a blurred, zoomed copy
         of itself so the letterbox gaps are filled instead of empty bars. -->
    <div v-if="fit === 'blur'" class="overflow-hidden" v-bind="$attrs">
      <img :src="objectUrl" alt="" aria-hidden="true"
        class="absolute inset-0 w-full h-full object-cover scale-110 blur-xl" />
      <img :src="objectUrl" :alt="alt"
        class="absolute inset-0 w-full h-full object-contain" />
    </div>
    <img v-else :src="objectUrl" :alt="alt" v-bind="$attrs" />
  </template>
  <div v-else v-bind="$attrs" />
</template>

<script setup lang="ts">
import { ref, watch, onMounted, onBeforeUnmount } from "vue";
import { api } from "@/api/client";

defineOptions({ inheritAttrs: false });

const props = withDefaults(
  defineProps<{ src: string; alt?: string; fit?: "cover" | "contain" | "blur" }>(),
  { fit: "cover" },
);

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
