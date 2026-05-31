<template>
  <aside class="bg-neutral-50 p-5 lg:sticky lg:top-0 lg:h-[80vh] lg:overflow-y-auto">
    <div class="relative aspect-[3/4] rounded-xl overflow-hidden bg-neutral-200">
      <AuthedImage v-if="mainUrl" :src="mainUrl" class="absolute inset-0 w-full h-full object-cover" />
      <div v-else class="absolute inset-0 grid place-items-center text-neutral-400 text-sm">no main photo</div>
      <div class="absolute inset-0 bg-gradient-to-t from-black/70 via-transparent to-transparent" />
      <div v-if="donor.passport"
        class="absolute top-3 left-3 inline-flex items-center gap-1 rounded-full bg-white/30 backdrop-blur px-2 py-1 text-xs text-white">
        <span>{{ flag }}</span><span class="font-medium uppercase">{{ ccShort }}</span>
      </div>
      <div class="absolute bottom-3 left-4 right-4 text-white font-medium">
        {{ donor.name || "—" }} · {{ genderGlyph }} · {{ donor.age ?? "—" }}
      </div>
    </div>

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

    <div v-if="editing" class="mt-4">
      <PhotoUpload :donor-id="donor.id || 'new'" category="Main" :order-index="0" @uploaded="$emit('photo-uploaded', $event)" />
    </div>
  </aside>
</template>

<script setup lang="ts">
import { computed } from "vue";
import { useI18n } from "vue-i18n";
import type { CardDto, PhotoDto } from "@/api/types";
import { photoContentUrl } from "@/api/photos";
import { passportToFlag } from "@/lib/flag-emoji";
import PhotoUpload from "@/components/photo/PhotoUpload.vue";
import Stat from "@/components/ui/Stat.vue";
import AuthedImage from "@/components/ui/AuthedImage.vue";

const props = defineProps<{ donor: CardDto; editing: boolean; photos: PhotoDto[] }>();
defineEmits<{ "photo-uploaded": [p: PhotoDto] }>();
const { t } = useI18n();

const mainUrl = computed(() => {
  const main = props.photos.find(p => p.category === "Main") ?? props.photos[0];
  return main ? photoContentUrl(main.id) : null;
});
const flag = computed(() => passportToFlag(props.donor.passport));
const ccShort = computed(() => props.donor.passport?.slice(0, 2).toUpperCase() ?? "");
const genderGlyph = computed(() =>
  props.donor.gender === "Male" ? "♂" : props.donor.gender === "Female" ? "♀" : "?");
</script>
