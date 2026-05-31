import { defineStore } from "pinia";
import type { FilterState } from "@/lib/url-state";

type MultiKey = "ageGroups" | "heightGroups" | "blood" | "eyes" | "hair" | "passport" | "location" | "tags";

interface State extends FilterState {}

const empty: State = {
  donorType: null,
  ageGroups: [], heightGroups: [], blood: [], eyes: [], hair: [], passport: [], location: [], tags: [],
  search: "", page: 1, pageSize: 24,
};

export const useFiltersStore = defineStore("filters", {
  state: (): State => ({ ...empty }),
  getters: {
    hasActive(s): boolean {
      return s.donorType !== null
        || s.search.length > 0
        || (["ageGroups","heightGroups","blood","eyes","hair","passport","location","tags"] as MultiKey[])
          .some(k => (s[k]?.length ?? 0) > 0);
    },
  },
  actions: {
    toggleMulti(key: MultiKey, value: string) {
      const arr = (this[key] ?? []) as string[];
      const idx = arr.indexOf(value);
      if (idx >= 0) arr.splice(idx, 1);
      else arr.push(value);
      (this[key] as string[]) = arr;
    },
    reset() {
      Object.assign(this, { ...empty });
    },
    apply(partial: Partial<State>) {
      Object.assign(this, partial);
    },
  },
});
