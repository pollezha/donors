<template>
  <div class="fixed inset-0 z-40 flex justify-end">
    <!-- Backdrop -->
    <Transition name="fade" appear>
      <div class="absolute inset-0 bg-black/40" @click="$emit('close')" />
    </Transition>

    <!-- Right-side detail drawer -->
    <Transition name="slide" appear>
      <div class="relative h-full w-full sm:max-w-xl lg:max-w-2xl bg-white shadow-2xl flex flex-col">
        <!-- Fixed header -->
        <header class="flex items-center justify-between gap-2 p-4 border-b border-neutral-200 shadow-sm shrink-0">
          <h2 class="text-lg font-semibold tracking-tight truncate">
            {{ donors.currentLoading ? t("common.loading") : (draft.name || t("modal.newDonor")) }}
          </h2>
          <div v-if="!donors.currentLoading" class="flex items-center gap-2 shrink-0">
            <button v-if="!editing && props.id !== 'new'"
              class="rounded-lg border border-red-300 px-3.5 py-2 text-sm font-medium text-red-600 hover:bg-red-50 transition-colors focus:outline-none focus-visible:ring-2 focus-visible:ring-red-500/70 focus-visible:ring-offset-1"
              @click="deleteDonor">{{ t("modal.delete") }}</button>
            <button v-if="!editing"
              class="rounded-lg border border-neutral-300 px-3.5 py-2 text-sm font-medium hover:bg-neutral-50 transition-colors focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1"
              @click="editing = true">{{ t("modal.edit") }}</button>
            <template v-else>
              <button
                class="rounded-lg border border-neutral-300 px-3.5 py-2 text-sm font-medium hover:bg-neutral-50 transition-colors focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1"
                @click="cancel">{{ t("modal.cancel") }}</button>
              <button
                class="rounded-lg bg-neutral-900 text-white px-3.5 py-2 text-sm font-medium hover:bg-neutral-800 transition-colors focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 disabled:opacity-50"
                :disabled="saving" @click="save">{{ saving ? "…" : t("modal.save") }}</button>
            </template>
            <button
              class="ml-1 p-2 rounded-lg text-neutral-500 hover:text-neutral-900 hover:bg-neutral-100 transition-colors focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1"
              aria-label="Close" @click="$emit('close')">✕</button>
          </div>
          <button v-else
            class="p-2 rounded-lg text-neutral-500 hover:text-neutral-900 hover:bg-neutral-100 transition-colors focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1"
            aria-label="Close" @click="$emit('close')">✕</button>
        </header>

        <!-- Single scroll area (photo on top, fields below) -->
        <div class="flex-1 overflow-y-auto">
          <div v-if="donors.currentLoading" class="p-12 text-center text-neutral-500">{{ t("common.loading") }}</div>
          <template v-else-if="props.id === 'new' || donor">
            <ModalLeftColumn
              :donor="draft"
              :editing="editing"
              :main-item="mainItem"
              @add-photo="({ category, file }) => addPhoto(category, file)"
            />
            <ModalRightColumn
              :donor="draft"
              :editing="editing"
              :gallery-items="galleryItems"
              :childhood-items="childhoodItems"
              @add-photo="({ category, file }) => addPhoto(category, file)"
              @remove-photo="removePhoto"
            />
          </template>
        </div>
      </div>
    </Transition>
  </div>
</template>

<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from "vue";
import { useI18n } from "vue-i18n";
import { useDonorsStore } from "@/stores/donors";
import { useFiltersStore } from "@/stores/filters";
import { useConfirmStore } from "@/stores/confirm";
import { updateCard, createCard, deleteCard } from "@/api/cards";
import { listPhotos, uploadPhoto, deletePhoto } from "@/api/photos";
import { computeAgeGroup, computeHeightGroup, computeDonorType } from "@/lib/groups";
import type { CardDto, PhotoCategory, PhotoDto } from "@/api/types";
import ModalLeftColumn from "./ModalLeftColumn.vue";
import ModalRightColumn from "./ModalRightColumn.vue";

export interface NormalizedItem {
  key: string;
  photoId?: string;
  localUrl?: string;
}

export interface PendingPhoto {
  tempId: string;
  category: PhotoCategory;
  file: File;
  url: string;
}

const props = defineProps<{ id: string }>();
const emit = defineEmits<{ close: []; saved: [c: CardDto] }>();
const { t } = useI18n();
const donors = useDonorsStore();
const filters = useFiltersStore();
const confirm = useConfirmStore();

const donor = computed(() => donors.current);
const draft = ref<CardDto>(emptyCard());
const editing = ref(false);
const saving = ref(false);
const photos = ref<PhotoDto[]>([]);
const pending = ref<PendingPhoto[]>([]);

// Incrementing counter for stable tempIds (no Math.random / Date)
let _tempCounter = 0;
function nextTempId(): string {
  _tempCounter += 1;
  return `pending-${_tempCounter}`;
}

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

onBeforeUnmount(() => {
  // Revoke any remaining pending object URLs
  for (const p of pending.value) {
    URL.revokeObjectURL(p.url);
  }
  pending.value = [];
});

watch(donor, (d) => { if (d) draft.value = { ...d }; });

function cancel() {
  editing.value = false;
  for (const p of pending.value) URL.revokeObjectURL(p.url);
  pending.value = [];
  if (props.id !== "new" && donor.value) draft.value = { ...donor.value };
}

function orderIndexForCategory(category: PhotoCategory): number {
  const persistedCount = photos.value.filter(p => p.category === category).length;
  const pendingCount = pending.value.filter(p => p.category === category).length;
  return persistedCount + pendingCount;
}

async function addPhoto(category: PhotoCategory, file: File): Promise<void> {
  // Main is single-valued: replacing it drops any prior pending Main preview.
  if (category === "Main") {
    pending.value = pending.value.filter((p) => {
      if (p.category === "Main") { URL.revokeObjectURL(p.url); return false; }
      return true;
    });
  }

  const tempId = nextTempId();
  const url = URL.createObjectURL(file);
  const entry: PendingPhoto = { tempId, category, file, url };
  pending.value.push(entry);

  // For existing donors: upload immediately
  if (props.id !== "new" && draft.value.id) {
    const idx = orderIndexForCategory(category) - 1; // we already pushed, subtract 1 for current
    try {
      const p = await uploadPhoto(draft.value.id, file, category, idx);
      photos.value.push(p);
      let ids = [...draft.value.photoIds, p.id];
      // Replacing Main: stop referencing the previous Main(s) so save() deletes them.
      if (category === "Main") {
        const staleMainIds = photos.value
          .filter((ph) => ph.category === "Main" && ph.id !== p.id)
          .map((ph) => ph.id);
        ids = ids.filter((id) => !staleMainIds.includes(id));
      }
      draft.value.photoIds = ids;
      // Remove pending entry and revoke its url
      const i = pending.value.findIndex(x => x.tempId === tempId);
      if (i !== -1) {
        URL.revokeObjectURL(pending.value[i].url);
        pending.value.splice(i, 1);
      }
    } catch {
      // Upload failed: remove pending entry
      const i = pending.value.findIndex(x => x.tempId === tempId);
      if (i !== -1) {
        URL.revokeObjectURL(pending.value[i].url);
        pending.value.splice(i, 1);
      }
    }
  }
  // For new donors: leave in pending (deferred upload on save)
}

async function removePhoto(arg: string): Promise<void> {
  // Check if it's a pending entry (tempId)
  const pendingIdx = pending.value.findIndex(p => p.tempId === arg);
  if (pendingIdx !== -1) {
    URL.revokeObjectURL(pending.value[pendingIdx].url);
    pending.value.splice(pendingIdx, 1);
    return;
  }
  // Otherwise treat as persisted photoId
  await deletePhoto(arg);
  photos.value = photos.value.filter(p => p.id !== arg);
  draft.value.photoIds = draft.value.photoIds.filter(id => id !== arg);
}

// Derived normalized item lists
const mainItem = computed((): NormalizedItem | null => {
  // Last pending Main if any
  const pendingMains = pending.value.filter(p => p.category === "Main");
  if (pendingMains.length > 0) {
    const last = pendingMains[pendingMains.length - 1];
    return { key: last.tempId, localUrl: last.url };
  }
  // The persisted Main currently referenced by the draft (the new one after a replace),
  // falling back to the first Main on disk.
  const mains = photos.value.filter(p => p.category === "Main");
  const current = mains.find(p => draft.value.photoIds.includes(p.id)) ?? mains[0];
  if (current) {
    return { key: current.id, photoId: current.id };
  }
  return null;
});

const galleryItems = computed((): NormalizedItem[] => {
  const persisted = photos.value
    .filter(p => p.category === "Gallery")
    .map(p => ({ key: p.id, photoId: p.id } as NormalizedItem));
  const pend = pending.value
    .filter(p => p.category === "Gallery")
    .map(p => ({ key: p.tempId, localUrl: p.url } as NormalizedItem));
  return [...persisted, ...pend];
});

const childhoodItems = computed((): NormalizedItem[] => {
  const persisted = photos.value
    .filter(p => p.category === "Childhood")
    .map(p => ({ key: p.id, photoId: p.id } as NormalizedItem));
  const pend = pending.value
    .filter(p => p.category === "Childhood")
    .map(p => ({ key: p.tempId, localUrl: p.url } as NormalizedItem));
  return [...persisted, ...pend];
});

// The catalog card shows photoIds[0], so the Main photo must come first.
function mainFirstIds(ids: string[]): string[] {
  const mainId = photos.value.find(p => p.category === "Main" && ids.includes(p.id))?.id;
  return mainId ? [mainId, ...ids.filter(id => id !== mainId)] : ids;
}

async function save() {
  saving.value = true;
  try {
    // Derive computed fields so they are never hand-entered.
    draft.value.ageGroup = computeAgeGroup(draft.value.age);
    draft.value.heightGroup = computeHeightGroup(draft.value.height);
    draft.value.donorType = computeDonorType(draft.value.gender) ?? draft.value.donorType;

    const previousMainId = donor.value?.photoIds.find((id) => {
      const ph = photos.value.find(p => p.id === id);
      return ph?.category === "Main" && !draft.value.photoIds.includes(id);
    }) ?? null;

    if (props.id === "new") {
      // Create the card first
      const c = await createCard({ ...draft.value });
      if (c) {
        // Upload deferred pending photos with a per-category orderIndex
        const newIds: string[] = [];
        let mainUploadedId: string | null = null;
        const orderByCategory: Record<string, number> = {};
        for (const entry of pending.value) {
          const ix = orderByCategory[entry.category] ?? 0;
          orderByCategory[entry.category] = ix + 1;
          try {
            const p = await uploadPhoto(c.id, entry.file, entry.category, ix);
            newIds.push(p.id);
            if (entry.category === "Main") mainUploadedId = p.id;
          } catch {
            // skip failed uploads
          }
        }
        // If any photos were uploaded, update the card — Main photo first (card thumbnail).
        let finalCard = c;
        if (newIds.length > 0) {
          const ordered = mainUploadedId
            ? [mainUploadedId, ...newIds.filter(id => id !== mainUploadedId)]
            : newIds;
          const updated = await updateCard(c.id, { ...c, photoIds: [...c.photoIds, ...ordered] });
          if (updated) finalCard = updated;
        }
        // Revoke and clear all pending urls
        for (const entry of pending.value) {
          URL.revokeObjectURL(entry.url);
        }
        pending.value = [];
        editing.value = false;
        donors.current = finalCard;
        draft.value = { ...finalCard };
        emit("saved", finalCard);
        donors.fetchList({ ...filters.$state });
      }
    } else {
      draft.value.photoIds = mainFirstIds(draft.value.photoIds);
      const c = await updateCard(props.id, { ...draft.value });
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
    }
  } finally { saving.value = false; }
}

async function deleteDonor() {
  const ok = await confirm.ask({
    title: t("confirm.deleteTitle"),
    message: t("confirm.deleteMessage"),
    confirmText: t("confirm.deleteConfirm"),
    cancelText: t("confirm.cancel"),
    tone: "danger",
  });
  if (!ok) return;
  await deleteCard(props.id);
  donors.fetchList({ ...filters.$state });
  emit("close");
}

</script>

<style scoped>
.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.2s ease;
}
.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}
.slide-enter-active,
.slide-leave-active {
  transition: transform 0.28s cubic-bezier(0.16, 1, 0.3, 1);
}
.slide-enter-from,
.slide-leave-to {
  transform: translateX(100%);
}
</style>
