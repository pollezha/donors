<template>
  <section class="border-b border-neutral-200 py-4">
    <h3 class="text-xs font-semibold uppercase tracking-wide text-neutral-500 mb-3">{{ t("modal.section.tags") }}</h3>

    <!-- View mode: chips or dash -->
    <div v-if="!editing" class="flex flex-wrap gap-2">
      <span v-for="tag in donor.tags" :key="tag"
        class="rounded-full border border-neutral-300 px-3 py-1 text-xs">{{ tag }}</span>
      <span v-if="donor.tags.length === 0" class="text-sm text-neutral-400">—</span>
    </div>

    <!-- Edit mode: chips with × + inline add row -->
    <div v-else class="space-y-2">
      <div class="flex flex-wrap gap-2">
        <span
          v-for="tag in donor.tags"
          :key="tag"
          class="inline-flex items-center gap-1 rounded-full border border-neutral-300 bg-neutral-100 px-3 py-1 text-xs"
        >
          {{ tag }}
          <button
            type="button"
            class="ml-1 text-neutral-500 hover:text-red-600 leading-none"
            @click="removeTag(tag)"
            aria-label="Remove tag"
          >×</button>
        </span>
      </div>
      <!-- Add row -->
      <div class="flex items-center gap-2">
        <input
          v-model="newTag"
          type="text"
          class="rounded-lg border px-2 py-1 text-sm flex-1 min-w-0"
          :placeholder="t('modal.addTag')"
          @keydown.enter.prevent="addTag"
        />
        <button
          type="button"
          class="rounded-lg border px-3 py-1 text-sm hover:bg-neutral-50"
          @click="addTag"
        >+</button>
      </div>
    </div>
  </section>
</template>
<script setup lang="ts">
import { ref } from "vue";
import { useI18n } from "vue-i18n";
import type { CardDto } from "@/api/types";

const props = defineProps<{ donor: CardDto; editing: boolean }>();
const { t } = useI18n();

const newTag = ref("");

function addTag() {
  const trimmed = newTag.value.trim();
  if (trimmed && !props.donor.tags.includes(trimmed)) {
    props.donor.tags.push(trimmed);
  }
  newTag.value = "";
}

function removeTag(tag: string) {
  const idx = props.donor.tags.indexOf(tag);
  if (idx !== -1) props.donor.tags.splice(idx, 1);
}
</script>
