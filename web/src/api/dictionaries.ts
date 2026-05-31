import { api } from "./client";

export interface DictionaryEntry {
  id: string;
  value: string;
  code: string | null;
}

export interface Dictionaries {
  eyes: DictionaryEntry[];
  hair: DictionaryEntry[];
  blood: DictionaryEntry[];
  country: DictionaryEntry[];
}

export async function getDictionaries(): Promise<Dictionaries> {
  const r = await api.get("/dictionaries");
  const d = r.data ?? {};
  return {
    eyes: d.eyes ?? [],
    hair: d.hair ?? [],
    blood: d.blood ?? [],
    country: d.country ?? [],
  };
}
