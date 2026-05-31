import { defineStore } from "pinia";
import { getDictionaries, type DictionaryEntry } from "@/api/dictionaries";
import { ccToFlag } from "@/lib/flag-emoji";

interface ResolvedEntry {
  value: string;
  code: string | null;
}

interface State {
  loaded: boolean;
  loading: boolean;
  eyes: DictionaryEntry[];
  hair: DictionaryEntry[];
  blood: DictionaryEntry[];
  country: DictionaryEntry[];
  byId: Map<string, ResolvedEntry>;
}

export const useDictionariesStore = defineStore("dictionaries", {
  state: (): State => ({
    loaded: false,
    loading: false,
    eyes: [],
    hair: [],
    blood: [],
    country: [],
    byId: new Map<string, ResolvedEntry>(),
  }),

  getters: {
    eyeOptions: (s): string[] => s.eyes.map((e) => e.id),
    hairOptions: (s): string[] => s.hair.map((e) => e.id),
    bloodOptions: (s): string[] => s.blood.map((e) => e.id),
    passportOptions: (s): string[] => s.country.map((c) => c.id),
    locationOptions: (s): string[] => s.country.map((c) => c.id),
  },

  actions: {
    valueOf(id: string | null | undefined): string {
      if (!id) return "";
      return this.byId.get(id)?.value ?? "";
    },

    codeOf(id: string | null | undefined): string | null {
      if (!id) return null;
      return this.byId.get(id)?.code ?? null;
    },

    flagFor(id: string | null | undefined): string {
      return ccToFlag(this.codeOf(id));
    },

    labelOf(_group: string, id: string | null | undefined): string {
      return this.valueOf(id);
    },

    async load() {
      if (this.loaded || this.loading) return;
      this.loading = true;
      try {
        const data = await getDictionaries();
        this.eyes = data.eyes;
        this.hair = data.hair;
        this.blood = data.blood;
        this.country = data.country;
        const map = new Map<string, ResolvedEntry>();
        for (const e of [...data.eyes, ...data.hair, ...data.blood, ...data.country]) {
          map.set(e.id, { value: e.value, code: e.code });
        }
        this.byId = map;
        this.loaded = true;
      } catch (err) {
        console.error("[dictionaries] failed to load:", err);
      } finally {
        this.loading = false;
      }
    },
  },
});
