<template>
  <Teleport to="body">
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
  </Teleport>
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
// Existing-donor: ids of already-saved photos the user removed this edit session.
// Applied (deleted server-side) only on Save; cleared on Cancel so removals revert.
const pendingDeletions = ref<string[]>([]);

// Incrementing counter for stable tempIds (no Math.random / Date)
let _tempCounter = 0;
function nextTempId(): string {
  _tempCounter += 1;
  return `pending-${_tempCounter}`;
}

// Lock background scroll while the drawer is open so the catalog behind the
// semi-transparent backdrop can't scroll/repaint through it.
let prevBodyOverflow = "";

onMounted(async () => {
  prevBodyOverflow = document.body.style.overflow;
  document.body.style.overflow = "hidden";
  // Flag the open state so global CSS can drop backdrop-filter on the sticky bars
  // (their GPU layer flickers through the drawer otherwise).
  document.body.classList.add("modal-open");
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
  document.body.style.overflow = prevBodyOverflow;
  document.body.classList.remove("modal-open");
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
  if (localPending.value.length > 0 || pendingDeletions.value.length > 0) return true;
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
  pendingDeletions.value = [];
  editing.value = false;
  if (donor.value) draft.value = { ...donor.value };
}

function addPhoto(category: PhotoCategory, file: File): void {
  // Both new and existing donors defer photo changes until Save, so Cancel can
  // revert them. New-donor pending lives in the store; existing-donor in localPending.
  if (props.id === "new") {
    draftStore.addPendingPhoto(category, file);
    return;
  }
  // Main is single-valued: replacing it drops any prior pending Main preview.
  if (category === "Main") {
    localPending.value = localPending.value.filter((p) => {
      if (p.category === "Main") { URL.revokeObjectURL(p.url); return false; }
      return true;
    });
  }
  const tempId = nextTempId();
  localPending.value.push({ tempId, category, file, url: URL.createObjectURL(file) });
}

function removePhoto(arg: string): void {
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
  // Already-saved photo: mark for deletion on Save (revertible until then).
  if (!pendingDeletions.value.includes(arg)) pendingDeletions.value.push(arg);
}

// Derived normalized item lists
const mainItem = computed((): NormalizedItem | null => {
  // Last pending Main if any
  const pendingMains = pending.value.filter(p => p.category === "Main");
  if (pendingMains.length > 0) {
    const last = pendingMains[pendingMains.length - 1];
    return { key: last.tempId, localUrl: last.url };
  }
  // The persisted Main (lowest orderIndex), unless it's marked for deletion.
  const mains = photos.value.filter(p => p.category === "Main" && !pendingDeletions.value.includes(p.id));
  const current = [...mains].sort((a, b) => a.orderIndex - b.orderIndex)[0];
  if (current) {
    return { key: current.id, photoId: current.id };
  }
  return null;
});

const galleryItems = computed((): NormalizedItem[] => {
  const persisted = photos.value
    .filter(p => p.category === "Gallery" && !pendingDeletions.value.includes(p.id))
    .map(p => ({ key: p.id, photoId: p.id } as NormalizedItem));
  const pend = pending.value
    .filter(p => p.category === "Gallery")
    .map(p => ({ key: p.tempId, localUrl: p.url } as NormalizedItem));
  return [...persisted, ...pend];
});

const childhoodItems = computed((): NormalizedItem[] => {
  const persisted = photos.value
    .filter(p => p.category === "Childhood" && !pendingDeletions.value.includes(p.id))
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
      const c = await updateCard(props.id, { ...draft.value });
      if (c) {
        // Apply the deferred photo edits now (kept revertible until Save).
        const orderByCategory: Record<string, number> = {};
        for (const entry of localPending.value) {
          const ix = orderByCategory[entry.category] ?? 0;
          orderByCategory[entry.category] = ix + 1;
          try {
            await uploadPhoto(props.id, entry.file, entry.category, ix);
          } catch {
            // skip failed uploads
          }
        }
        // Replacing Main: drop the old persisted Main(s) once a new one was added.
        const toDelete = new Set(pendingDeletions.value);
        if (localPending.value.some((p) => p.category === "Main")) {
          for (const ph of photos.value) if (ph.category === "Main") toDelete.add(ph.id);
        }
        for (const id of toDelete) {
          try { await deletePhoto(id); } catch { /* ignore */ }
        }
        // Reset pending photo state and refresh from the server.
        for (const p of localPending.value) URL.revokeObjectURL(p.url);
        localPending.value = [];
        pendingDeletions.value = [];
        photos.value = await listPhotos(props.id);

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
