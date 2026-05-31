<template>
  <AppShell>
    <!-- Sticky sub-bar: title + search + filter row -->
    <div class="sticky top-[57px] z-20 bg-neutral-50/80 backdrop-blur supports-[backdrop-filter]:bg-neutral-50/70 border-b border-neutral-100">
      <div class="max-w-6xl mx-auto px-4">
        <div class="flex flex-col sm:flex-row sm:items-center gap-3 py-3">
          <h2 class="text-2xl font-semibold tracking-tight">Donors</h2>
          <div class="sm:ml-auto"><SearchInput v-model="search" /></div>
        </div>

        <div class="flex items-center gap-3 pb-1">
          <div class="min-w-0 flex-1"><FilterBar :tag-options="['athletic','tall','musical','academic']" /></div>
          <button
            class="shrink-0 rounded-lg bg-neutral-900 text-white px-3.5 py-2 text-sm font-medium hover:bg-neutral-800 transition-colors focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 whitespace-nowrap min-h-[40px]"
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
import { filtersToQuery, parseFiltersFromQuery } from "@/lib/url-state";

const route = useRoute();
const router = useRouter();
const filters = useFiltersStore();
const donors = useDonorsStore();
const { t } = useI18n();

const search = computed({
  get: () => filters.search,
  set: (v) => (filters.search = v),
});

onMounted(() => {
  const parsed = parseFiltersFromQuery(route.query as any);
  filters.apply(parsed);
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

function openCreate() {
  router.push({ query: { ...route.query, donor: "new" } });
}
function closeModal() {
  const { donor: _, ...rest } = route.query;
  router.push({ query: rest });
}
</script>
