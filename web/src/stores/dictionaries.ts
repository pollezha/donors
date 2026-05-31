import { defineStore } from "pinia";
import { getDictionaries, type DictionaryEntry } from "@/api/dictionaries";
import { ccToFlag } from "@/lib/flag-emoji";

interface State {
  loaded: boolean;
  loading: boolean;
  eyes: DictionaryEntry[];
  hair: DictionaryEntry[];
  blood: DictionaryEntry[];
  country: DictionaryEntry[];
}

export const useDictionariesStore = defineStore("dictionaries", {
  state: (): State => ({
    loaded: false,
    loading: false,
    eyes: [],
    hair: [],
    blood: [],
    country: [],
  }),

  getters: {
    eyeColors: (s): string[] => s.eyes.map((e) => e.value),
    hairColors: (s): string[] => s.hair.map((e) => e.value),
    bloodGroups: (s): string[] => s.blood.map((e) => e.value),
    passports: (s): string[] => s.country.map((c) => c.value),
    locations: (s): string[] => s.country.map((c) => c.value),
    countryToCc: (s): Record<string, string> =>
      Object.fromEntries(
        s.country
          .filter((c) => c.code !== null)
          .map((c) => [c.value, c.code as string]),
      ),
  },

  actions: {
    flagFor(name: string | null | undefined): string {
      if (!name) return "🌐";
      const cc = (this.countryToCc as Record<string, string>)[name];
      return ccToFlag(cc);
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
        this.loaded = true;
      } catch (err) {
        console.error("[dictionaries] failed to load:", err);
      } finally {
        this.loading = false;
      }
    },
  },
});
