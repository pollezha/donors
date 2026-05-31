import { i18n } from "@/i18n";

type EnumNamespace = "donorType" | "gender" | "eyes" | "hair" | "blood" | "passport";

export function enumLabel(ns: EnumNamespace, key: string | null | undefined): string {
  if (!key) return "";
  const path = `${ns}.${key}`;
  // Dictionary values (e.g. ~185 countries) are mostly untranslated; only translate
  // when a key exists so vue-i18n doesn't spam "Not found ..." warnings. The canonical
  // key is already the English label, so fall back to it.
  return i18n.global.te(path) ? i18n.global.t(path) : key;
}
