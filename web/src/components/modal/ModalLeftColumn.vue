<template>
  <aside class="bg-neutral-50 p-5 border-b border-neutral-200">
    <!-- Main photo box: click-to-upload when editing -->
    <label
      class="relative block w-full max-w-[300px] mx-auto aspect-[3/4] max-h-[44vh] rounded-xl overflow-hidden bg-neutral-200"
      :class="editing ? 'cursor-pointer' : ''"
    >
      <!-- Hidden file input -->
      <input
        v-if="editing"
        ref="fileInput"
        type="file"
        accept="image/*"
        class="hidden"
        @change="onFileChange"
      />

      <!-- Image: localUrl (pending preview) or photoId (AuthedImage) or placeholder -->
      <img
        v-if="mainItem && mainItem.localUrl"
        :src="mainItem.localUrl"
        alt="main photo"
        class="absolute inset-0 w-full h-full object-cover"
      />
      <AuthedImage
        v-else-if="mainItem && mainItem.photoId"
        :src="photoContentUrl(mainItem.photoId)"
        class="absolute inset-0 w-full h-full object-cover"
      />
      <div v-else class="absolute inset-0 grid place-items-center text-neutral-400 text-sm">
        {{ editing ? t("modal.addPhoto") : "no photo" }}
      </div>

      <!-- Gradient overlay -->
      <div class="absolute inset-0 bg-gradient-to-t from-black/70 via-transparent to-transparent pointer-events-none" />

      <!-- Passport flag badge -->
      <div v-if="donor.passport"
        class="absolute top-3 left-3 inline-flex items-center gap-1 rounded-full bg-black/55 px-2 py-1 text-xs font-medium text-white ring-1 ring-white/15 pointer-events-none">
        <span>{{ flag }}</span>
      </div>

      <!-- Name / gender / age overlay -->
      <div class="absolute bottom-3 left-4 right-4 text-white font-medium pointer-events-none">
        {{ donor.name || "—" }} · {{ genderGlyph }} · {{ donor.age ?? "—" }}
      </div>

      <!-- Hover hint when editing -->
      <div v-if="editing"
        class="absolute inset-0 bg-black/0 hover:bg-black/30 transition grid place-items-center pointer-events-none">
        <span class="opacity-0 hover:opacity-100 text-white text-sm font-medium transition select-none">
          {{ t("modal.changePhoto") }}
        </span>
      </div>
    </label>

    <!-- VIEW: stat cards + price (edit-mode fields live in the right column) -->
    <template v-if="!editing">
      <div class="grid grid-cols-2 gap-3 mt-4">
        <Stat :label="t('card.type')" :value="t(`donorType.${donor.donorType}`)" />
        <Stat :label="t('card.ageGroup')" :value="donor.ageGroup ?? '—'" class-value="tabular-nums" />
        <Stat :label="t('card.heightGroup')" :value="donor.heightGroup ?? '—'" class-value="tabular-nums" />
        <Stat :label="t('card.extId')" :value="String(donor.externalId ?? '—')" class-value="tabular-nums" />
        <Stat :label="t('filter.passport')" :value="passportLabel" />
        <Stat :label="t('filter.location')" :value="locationLabel" />
      </div>

      <div class="mt-4 rounded-xl bg-white p-4 border border-neutral-200">
        <div class="text-xs font-semibold uppercase tracking-wide text-neutral-500">{{ t("card.price") }}</div>
        <div class="text-2xl font-semibold text-emerald-600 tabular-nums mt-1">{{ donor.price || "—" }}</div>
      </div>
    </template>
  </aside>
</template>

<script setup lang="ts">
import { computed } from "vue";
import { useI18n } from "vue-i18n";
import type { CardDto } from "@/api/types";
import type { PhotoCategory } from "@/api/types";
import type { NormalizedItem } from "./DonorModal.vue";
import { photoContentUrl } from "@/api/photos";
import { useDictionariesStore } from "@/stores/dictionaries";
import { enumLabel } from "@/lib/enum-labels";
import Stat from "@/components/ui/Stat.vue";
import AuthedImage from "@/components/ui/AuthedImage.vue";

const props = defineProps<{
  donor: CardDto;
  editing: boolean;
  mainItem: NormalizedItem | null;
}>();
const emit = defineEmits<{ "add-photo": [{ category: PhotoCategory; file: File }] }>();
const { t } = useI18n();
const dict = useDictionariesStore();

function onFileChange(e: Event) {
  const file = (e.target as HTMLInputElement).files?.[0];
  if (!file) return;
  emit("add-photo", { category: "Main", file });
  // Reset the input so the same file can be picked again
  (e.target as HTMLInputElement).value = "";
}

const flag = computed(() => dict.flagFor(props.donor.passport));
const genderGlyph = computed(() =>
  props.donor.gender === "Male" ? "♂" : props.donor.gender === "Female" ? "♀" : "?");
const passportLabel = computed(() => enumLabel("passport", dict.valueOf(props.donor.passport)) || "—");
const locationLabel = computed(() => dict.valueOf(props.donor.location) || "—");
</script>
