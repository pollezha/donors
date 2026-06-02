import { createI18n } from "vue-i18n";
import en from "./en.json";
import ru from "./ru.json";
import cn from "./cn.json";
import thai from "./thai.json";

export const SUPPORTED_LOCALES = ["en", "ru", "cn", "thai"] as const;
export type LocaleCode = (typeof SUPPORTED_LOCALES)[number];

export const i18n = createI18n({
  legacy: false,
  locale: (localStorage.getItem("ui.locale") as LocaleCode) ?? "en",
  fallbackLocale: "en",
  messages: { en, ru, cn, thai },
});

export function setLocale(code: LocaleCode) {
  i18n.global.locale.value = code;
  localStorage.setItem("ui.locale", code);
}
