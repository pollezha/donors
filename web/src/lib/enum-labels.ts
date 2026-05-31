import { i18n } from "@/i18n";

type EnumNamespace = "donorType" | "gender" | "eyes" | "hair" | "blood" | "passport";

export function enumLabel(ns: EnumNamespace, key: string | null | undefined): string {
  if (!key) return "";
  const path = `${ns}.${key}`;
  const t = i18n.global.t(path);
  return t === path ? key : t;
}
