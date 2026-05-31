<template>
  <div class="fixed inset-0 z-40 bg-black/50 overflow-y-auto" @click.self="$emit('close')">
    <div class="min-h-full grid place-items-center p-4">
      <div class="bg-white w-full max-w-5xl rounded-2xl shadow-2xl overflow-hidden">
        <div v-if="donors.currentLoading" class="p-12 text-center text-neutral-500">Loading…</div>
        <template v-else-if="props.id === 'new' || donor">
          <header class="flex items-center justify-between p-4 border-b">
            <h2 class="text-lg font-semibold">{{ draft.name || t("modal.newDonor") }}</h2>
            <div class="flex items-center gap-2">
              <button v-if="!editing"
                class="rounded-lg border px-3 py-1 text-sm hover:bg-neutral-50"
                @click="editing = true">{{ t("modal.edit") }}</button>
              <template v-else>
                <button class="rounded-lg border px-3 py-1 text-sm" @click="cancel">{{ t("modal.cancel") }}</button>
                <button class="rounded-lg bg-neutral-900 text-white px-3 py-1 text-sm" :disabled="saving" @click="save">{{ saving ? "…" : t("modal.save") }}</button>
              </template>
              <button class="ml-2 text-neutral-500 hover:text-neutral-900" @click="$emit('close')">✕</button>
            </div>
          </header>

          <div class="grid grid-cols-1 lg:grid-cols-[320px_1fr] gap-0">
            <ModalLeftColumn :donor="draft" :editing="editing" :photos="photos" @photo-uploaded="onPhotoUploaded" />
            <ModalRightColumn :donor="draft" :editing="editing" :photos="photos" @photo-uploaded="onPhotoUploaded" />
          </div>
        </template>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref, watch } from "vue";
import { useI18n } from "vue-i18n";
import { useDonorsStore } from "@/stores/donors";
import { useFiltersStore } from "@/stores/filters";
import { updateCard, createCard } from "@/api/cards";
import { listPhotos, deletePhoto } from "@/api/photos";
import type { CardDto, PhotoDto } from "@/api/types";
import ModalLeftColumn from "./ModalLeftColumn.vue";
import ModalRightColumn from "./ModalRightColumn.vue";

const props = defineProps<{ id: string }>();
const emit = defineEmits<{ close: []; saved: [c: CardDto] }>();
const { t } = useI18n();
const donors = useDonorsStore();
const filters = useFiltersStore();

const donor = computed(() => donors.current);
const draft = ref<CardDto>(emptyCard());
const editing = ref(false);
const saving = ref(false);
const photos = ref<PhotoDto[]>([]);

function emptyCard(): CardDto {
  return {
    id: "", externalId: null, name: "", donorType: "Sperm",
    gender: null, age: null, ageGroup: null, height: null, heightGroup: null,
    blood: null, eyes: null, hair: null, passport: null, location: null,
    moreInformation: null, analysis: null, amh: null, eggs: null,
    tags: [], price: null, source: null, contacts: null,
    notes: null, ownerNotes: null, videoUrl: null,
    photoIds: [], createdAt: "", updatedAt: "",
  };
}

onMounted(async () => {
  if (props.id === "new") {
    donors.clearCurrent();
    editing.value = true;
    draft.value = emptyCard();
  } else {
    await donors.fetchOne(props.id);
    if (donor.value) {
      draft.value = { ...donor.value };
      photos.value = await listPhotos(props.id);
    }
  }
});

watch(donor, (d) => { if (d) draft.value = { ...d }; });

function cancel() {
  editing.value = false;
  if (props.id !== "new" && donor.value) draft.value = { ...donor.value };
}

async function save() {
  saving.value = true;
  try {
    const previousMainId = donor.value?.photoIds.find((id) => {
      const ph = photos.value.find(p => p.id === id);
      return ph?.category === "Main" && !draft.value.photoIds.includes(id);
    }) ?? null;

    const c = props.id === "new"
      ? await createCard({ ...draft.value })
      : await updateCard(props.id, { ...draft.value });
    if (c) {
      if (previousMainId) {
        await deletePhoto(previousMainId);
        photos.value = photos.value.filter(p => p.id !== previousMainId);
      }
      editing.value = false;
      donors.current = c;
      draft.value = { ...c };
      emit("saved", c);
      donors.fetchList({ ...filters.$state });
    }
  } finally { saving.value = false; }
}

function onPhotoUploaded(p: PhotoDto) {
  if (p.category === "Main") {
    // Remove old Main photo ids from draft so save() can detect the replacement
    const oldMainIds = photos.value
      .filter(ph => ph.category === "Main")
      .map(ph => ph.id);
    draft.value.photoIds = draft.value.photoIds.filter(id => !oldMainIds.includes(id));
  }
  photos.value.push(p);
  draft.value.photoIds = [...draft.value.photoIds, p.id];
}
</script>
