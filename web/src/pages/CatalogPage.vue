<template>
  <AppShell>
    <!-- Sticky sub-bar: search + filter row -->
    <div class="sticky top-16 z-20 bg-neutral-50/80 backdrop-blur supports-[backdrop-filter]:bg-neutral-50/70 border-b border-neutral-100">
      <div class="max-w-6xl mx-auto px-4">
        <div class="py-3">
          <SearchInput v-model="search" />
        </div>

        <div class="flex items-center gap-5 pb-2">
          <div class="min-w-0 flex-1"><FilterBar :tag-options="['athletic','tall','musical','academic']" /></div>
          <button
            class="shrink-0 rounded-full border border-neutral-300 bg-white px-4 py-2 text-sm font-medium text-neutral-700 hover:bg-neutral-50 hover:border-neutral-400 transition-colors focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 whitespace-nowrap min-h-[40px]"
            @click="openCreate"
          >{{ t("card.addDonor") }}</button>
        </div>
      </div>
    </div>

    <div class="max-w-6xl mx-auto px-4 pb-12 pt-4">
      <CardGrid
        :cards="donors.items"
        :loading="donors.loading"
        :filtered="filters.hasActive"
        @reset="filters.reset()"
      />
    </div>

    <DonorModal
      v-if="route.query.donor"
      :id="String(route.query.donor)"
      @close="closeModal"
    />
  </AppShell>
</template>

<script setup lang="ts">
import { computed, onMounted, watch } from "vue";
import { useRoute, useRouter } from "vue-router";
import { useI18n } from "vue-i18n";
import AppShell from "@/components/AppShell.vue";
import SearchInput from "@/components/search/SearchInput.vue";
import FilterBar from "@/components/filters/FilterBar.vue";
import CardGrid from "@/components/catalog/CardGrid.vue";
import DonorModal from "@/components/modal/DonorModal.vue";
import { useFiltersStore } from "@/stores/filters";
import { useDonorsStore } from "@/stores/donors";
import { useDictionariesStore } from "@/stores/dictionaries";
import { useDraftStore } from "@/stores/draft";
import { useConfirmStore } from "@/stores/confirm";
import { filtersToQuery, parseFiltersFromQuery } from "@/lib/url-state";

const route = useRoute();
const router = useRouter();
const filters = useFiltersStore();
const donors = useDonorsStore();
const dictionaries = useDictionariesStore();
const draftStore = useDraftStore();
const confirm = useConfirmStore();
const { t } = useI18n();

const search = computed({
  get: () => filters.search,
  set: (v) => (filters.search = v),
});

onMounted(() => {
  const parsed = parseFiltersFromQuery(route.query as any);
  filters.apply(parsed);
  dictionaries.load();
});

watch(
  () => ({ ...filters.$state }),
  async (s) => {
    const q = filtersToQuery(s as any);
    const merged = { ...route.query, ...q };
    // remove keys not in new q (except donor — modal state)
    for (const k of Object.keys(route.query)) {
      if (k !== "donor" && !(k in q)) delete (merged as any)[k];
    }
    await router.replace({ query: merged });
    await donors.fetchList(s as any);
  },
  { deep: true, immediate: true },
);

async function openCreate() {
  if (draftStore.hasDraft) {
    const startOver = await confirm.ask({
      title: t("draft.resumeTitle"),
      message: t("draft.resumeMessage"),
      confirmText: t("draft.startOver"), // destructive → confirm(true)
      cancelText: t("draft.resume"),     // safe → cancel(false)/dismiss keeps the draft
      tone: "danger",
    });
    if (startOver) draftStore.clear();
  }
  router.push({ query: { ...route.query, donor: "new" } });
}
function closeModal() {
  const { donor: _, ...rest } = route.query;
  router.push({ query: rest });
}
</script>
