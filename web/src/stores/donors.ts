import { defineStore } from "pinia";
import { listCards, getCard } from "@/api/cards";
import type { CardDto } from "@/api/types";
import type { FilterState } from "@/lib/url-state";

interface State {
  items: CardDto[];
  page: number;
  pageSize: number;
  total: number;
  loading: boolean;
  error: string | null;
  current: CardDto | null;
  currentLoading: boolean;
}

export const useDonorsStore = defineStore("donors", {
  state: (): State => ({
    items: [], page: 1, pageSize: 24, total: 0,
    loading: false, error: null,
    current: null, currentLoading: false,
  }),
  actions: {
    async fetchList(f: FilterState) {
      this.loading = true;
      this.error = null;
      try {
        const r = await listCards({
          search: f.search || undefined,
          type: (f.donorType as "Sperm" | "Egg" | null) || undefined,
          page: f.page, pageSize: f.pageSize,
        });
        this.items = r.items;
        this.page = r.page;
        this.pageSize = r.pageSize;
        this.total = r.total;
      } catch (e: any) {
        this.error = e?.message ?? "Failed to load";
      } finally {
        this.loading = false;
      }
    },
    async fetchOne(id: string) {
      this.currentLoading = true;
      try {
        this.current = await getCard(id);
      } finally {
        this.currentLoading = false;
      }
    },
    clearCurrent() { this.current = null; },
  },
});
