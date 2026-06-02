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
import { useDraftStore, type PendingPhoto } from "@/stores/draft";
import { updateCard, createCard, deleteCard } from "@/api/cards";
import { listPhotos, uploadPhoto, deletePhoto } from "@/api/photos";
import { computeAgeGroup, computeHeightGroup, computeDonorType } from "@/lib/groups";
import { emptyCard } from "@/lib/card";
import type { CardDto, PhotoCategory, PhotoDto } from "@/api/types";
import ModalLeftColumn from "./ModalLeftColumn.vue";
import ModalRightColumn from "./ModalRightColumn.vue";

export interface NormalizedItem {
  key: string;
  photoId?: string;
  localUrl?: string;
}

const props = defineProps<{ id: string }>();
const emit = defineEmits<{ close: []; saved: [c: CardDto] }>();
const { t } = useI18n();
const donors = useDonorsStore();
const filters = useFiltersStore();
const confirm = useConfirmStore();
const draftStore = useDraftStore();

const donor = computed(() => donors.current);
const draft = ref<CardDto>(emptyCard());
const editing = ref(false);
const saving = ref(false);
const photos = ref<PhotoDto[]>([]);
// Existing-donor uploads are transient and local. New-donor pending photos live
// in the draft store so they survive the modal closing/reopening.
const localPending = ref<PendingPhoto[]>([]);
const pending = computed<PendingPhoto[]>(() =>
  props.id === "new" ? draftStore.pendingPhotos : localPending.value,
);

// Incrementing counter for stable tempIds (no Math.random / Date)
let _tempCounter = 0;
function nextTempId(): string {
  _tempCounter += 1;
  return `pending-${_tempCounter}`;
}

onMounted(async () => {
  if (props.id === "new") {
    donors.clearCurrent();
    editing.value = true;
    draft.value = draftStore.fields ? { ...draftStore.fields } : emptyCard();
  } else {
    await donors.fetchOne(props.id);
    if (donor.value) {
      draft.value = { ...donor.value };
      photos.value = await listPhotos(props.id);
    }
  }
});

onBeforeUnmount(() => {
  // New-donor pending photos are owned by the draft store (survive close/reopen).
  if (props.id === "new") return;
  for (const p of localPending.value) URL.revokeObjectURL(p.url);
  localPending.value = [];
});

watch(donor, (d) => { if (d) draft.value = { ...d }; });

// Unsaved-changes guard for Cancel. New donor: any draft content. Existing donor:
// the edited fields differ from the saved card.
const isDirty = computed((): boolean => {
  if (props.id === "new") return draftStore.hasDraft;
  if (!donor.value) return false;
  return JSON.stringify(draft.value) !== JSON.stringify(donor.value);
});

// Persist new-donor edits (text fields) to the draft store on every change.
const stopDraftPersist = watch(
  draft,
  (v) => { if (props.id === "new") draftStore.setFields(v); },
  { deep: true },
);

async function cancel() {
  // Only ask to confirm when there are unsaved changes to lose (new or existing).
  if (isDirty.value) {
    const ok = await confirm.ask({
      title: t("draft.discardTitle"),
      message: t("draft.discardMessage"),
      confirmText: t("draft.discardConfirm"),
      cancelText: t("confirm.cancel"),
      tone: "danger",
    });
    if (!ok) return; // keep editing
  }
  if (props.id === "new") {
    draftStore.clear(); // discard fields + pending photos + localStorage
    emit("close");
    return;
  }
  for (const p of localPending.value) URL.revokeObjectURL(p.url);
  localPending.value = [];
  editing.value = false;
  if (donor.value) draft.value = { ...donor.value };
}

function orderIndexForCategory(category: PhotoCategory): number {
  const persistedCount = photos.value.filter(p => p.category === category).length;
  const pendingCount = pending.value.filter(p => p.category === category).length;
  return persistedCount + pendingCount;
}

async function addPhoto(category: PhotoCategory, file: File): Promise<void> {
  if (props.id === "new") {
    // Deferred upload on save — store owns the preview lifecycle.
    draftStore.addPendingPhoto(category, file);
    return;
  }

  // Existing donor: optimistic local preview + immediate upload.
  if (category === "Main") {
    localPending.value = localPending.value.filter((p) => {
      if (p.category === "Main") { URL.revokeObjectURL(p.url); return false; }
      return true;
    });
  }
  const tempId = nextTempId();
  const url = URL.createObjectURL(file);
  localPending.value.push({ tempId, category, file, url });

  if (draft.value.id) {
    const idx = orderIndexForCategory(category) - 1; // we already pushed, subtract 1 for current
    try {
      const p = await uploadPhoto(draft.value.id, file, category, idx);
      if (category === "Main") {
        const staleMains = photos.value.filter((ph) => ph.category === "Main" && ph.id !== p.id);
        for (const stale of staleMains) {
          try { await deletePhoto(stale.id); } catch { /* ignore */ }
        }
        photos.value = photos.value.filter((ph) => !staleMains.some((s) => s.id === ph.id));
      }
      photos.value.push(p);
      const i = localPending.value.findIndex((x) => x.tempId === tempId);
      if (i !== -1) { URL.revokeObjectURL(localPending.value[i].url); localPending.value.splice(i, 1); }
    } catch {
      const i = localPending.value.findIndex((x) => x.tempId === tempId);
      if (i !== -1) { URL.revokeObjectURL(localPending.value[i].url); localPending.value.splice(i, 1); }
    }
  }
}

async function removePhoto(arg: string): Promise<void> {
  if (props.id === "new") {
    draftStore.removePendingPhoto(arg); // arg is a tempId for new donors
    return;
  }
  const pendingIdx = localPending.value.findIndex((p) => p.tempId === arg);
  if (pendingIdx !== -1) {
    URL.revokeObjectURL(localPending.value[pendingIdx].url);
    localPending.value.splice(pendingIdx, 1);
    return;
  }
  await deletePhoto(arg);
  photos.value = photos.value.filter((p) => p.id !== arg);
}

// Derived normalized item lists
const mainItem = computed((): NormalizedItem | null => {
  // Last pending Main if any
  const pendingMains = pending.value.filter(p => p.category === "Main");
  if (pendingMains.length > 0) {
    const last = pendingMains[pendingMains.length - 1];
    return { key: last.tempId, localUrl: last.url };
  }
  // The persisted Main (lowest orderIndex) from photos.
  const mains = photos.value.filter(p => p.category === "Main");
  const current = [...mains].sort((a, b) => a.orderIndex - b.orderIndex)[0];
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

async function save() {
  saving.value = true;
  try {
    // Derive computed fields so they are never hand-entered.
    draft.value.ageGroup = computeAgeGroup(draft.value.age);
    draft.value.heightGroup = computeHeightGroup(draft.value.height);
    draft.value.donorType = computeDonorType(draft.value.gender) ?? draft.value.donorType;

    if (props.id === "new") {
      // Create the card first (photos are managed by the photos service).
      const c = await createCard({ ...draft.value });
      if (c) {
        // Upload deferred pending photos with a per-category orderIndex.
        const orderByCategory: Record<string, number> = {};
        for (const entry of draftStore.pendingPhotos) {
          const ix = orderByCategory[entry.category] ?? 0;
          orderByCategory[entry.category] = ix + 1;
          try {
            await uploadPhoto(c.id, entry.file, entry.category, ix);
          } catch {
            // skip failed uploads
          }
        }
        stopDraftPersist();   // stop persisting before we swap draft to the saved card
        draftStore.clear();   // revoke pending urls + clear fields + localStorage
        editing.value = false;
        donors.current = c;
        draft.value = { ...c };
        emit("saved", c);
        donors.fetchList({ ...filters.$state });
      }
    } else {
      // Photos were already uploaded/deleted during add/remove.
      const c = await updateCard(props.id, { ...draft.value });
      if (c) {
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
