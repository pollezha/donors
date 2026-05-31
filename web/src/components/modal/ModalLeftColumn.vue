<template>
  <aside class="bg-neutral-50 p-5 lg:sticky lg:top-0 lg:h-[80vh] lg:overflow-y-auto">
    <!-- Main photo box: click-to-upload when editing -->
    <label
      class="relative block aspect-[3/4] rounded-xl overflow-hidden bg-neutral-200"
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
        class="absolute top-3 left-3 inline-flex items-center gap-1 rounded-full bg-white/30 backdrop-blur px-2 py-1 text-xs text-white pointer-events-none">
        <span>{{ flag }}</span><span class="font-medium uppercase">{{ ccShort }}</span>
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

    <!-- VIEW: stat cards + price -->
    <template v-if="!editing">
      <div class="grid grid-cols-2 gap-3 mt-4">
        <Stat :label="t('card.type')" :value="t(`donorType.${donor.donorType}`)" />
        <Stat :label="t('card.ageGroup')" :value="donor.ageGroup ?? '—'" />
        <Stat :label="t('card.heightGroup')" :value="donor.heightGroup ?? '—'" />
        <Stat :label="t('card.extId')" :value="String(donor.externalId ?? '—')" />
      </div>

      <div class="mt-4 rounded-xl bg-white p-4 border">
        <div class="text-xs uppercase text-neutral-500">{{ t("card.price") }}</div>
        <div class="text-2xl font-semibold text-emerald-600">{{ donor.price || "—" }}</div>
      </div>
    </template>

    <!-- EDIT: editable fields -->
    <div v-else class="mt-4 rounded-xl bg-white px-3 border divide-y">
      <EditField :label="t('card.name')" :model-value="donor.name" :editing="true" kind="text"
        @update:model-value="donor.name = ($event as string | null) ?? ''" />
      <EditField :label="t('card.gender')" :model-value="donor.gender" :editing="true" kind="select"
        :options="GENDERS" :label-fn="(k) => t(`gender.${k}`)"
        @update:model-value="donor.gender = $event as any" />
      <EditField :label="t('card.age')" :model-value="donor.age" :editing="true" kind="number"
        @update:model-value="donor.age = $event as any" />
      <EditField :label="t('card.type')" :model-value="donor.donorType" :editing="true" kind="select"
        :options="DONOR_TYPES" :label-fn="(k) => t(`donorType.${k}`)"
        @update:model-value="donor.donorType = ($event || donor.donorType) as any" />
      <EditField :label="t('card.ageGroup')" :model-value="donor.ageGroup" :editing="true" kind="text"
        @update:model-value="donor.ageGroup = $event as any" />
      <EditField :label="t('card.heightGroup')" :model-value="donor.heightGroup" :editing="true" kind="text"
        @update:model-value="donor.heightGroup = $event as any" />
      <EditField :label="t('card.extId')" :model-value="donor.externalId" :editing="true" kind="number"
        @update:model-value="donor.externalId = $event as any" />
      <EditField :label="t('card.price')" :model-value="donor.price" :editing="true" kind="text"
        @update:model-value="donor.price = $event as any" />
    </div>
  </aside>
</template>

<script setup lang="ts">
import { computed } from "vue";
import { useI18n } from "vue-i18n";
import type { CardDto } from "@/api/types";
import type { PhotoCategory } from "@/api/types";
import type { NormalizedItem } from "./DonorModal.vue";
import { photoContentUrl } from "@/api/photos";
import { passportToFlag } from "@/lib/flag-emoji";
import Stat from "@/components/ui/Stat.vue";
import AuthedImage from "@/components/ui/AuthedImage.vue";
import EditField from "./EditField.vue";

const props = defineProps<{
  donor: CardDto;
  editing: boolean;
  mainItem: NormalizedItem | null;
}>();
const emit = defineEmits<{ "add-photo": [{ category: PhotoCategory; file: File }] }>();
const { t } = useI18n();

const GENDERS = ["Male", "Female"];
const DONOR_TYPES = ["Sperm", "Egg"];

function onFileChange(e: Event) {
  const file = (e.target as HTMLInputElement).files?.[0];
  if (!file) return;
  emit("add-photo", { category: "Main", file });
  // Reset the input so the same file can be picked again
  (e.target as HTMLInputElement).value = "";
}

const flag = computed(() => passportToFlag(props.donor.passport));
const ccShort = computed(() => props.donor.passport?.slice(0, 2).toUpperCase() ?? "");
const genderGlyph = computed(() =>
  props.donor.gender === "Male" ? "♂" : props.donor.gender === "Female" ? "♀" : "?");
</script>
