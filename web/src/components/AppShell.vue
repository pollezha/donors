<template>
  <div class="min-h-screen flex flex-col">
    <header class="sticky top-0 z-30 bg-white/80 backdrop-blur supports-[backdrop-filter]:bg-white/60 border-b border-neutral-200">
      <div class="max-w-6xl mx-auto px-4 h-16 flex items-center gap-3">
        <h1 class="text-xl font-semibold tracking-tight">{{ t("app.title") }}</h1>
        <div class="ml-auto flex items-center gap-2">
          <LocaleSwitcher />
          <button
            class="rounded-lg border border-neutral-300 px-3.5 py-2 text-sm font-medium text-neutral-700 hover:bg-neutral-50 transition-colors focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 min-h-[40px]"
            @click="logout"
          >
            {{ t("app.logout") }}
          </button>
        </div>
      </div>
    </header>
    <main class="flex-1"><slot /></main>
    <footer class="border-t border-neutral-100 bg-white">
      <div class="max-w-6xl mx-auto px-4 py-1">
        <AuthorCredit />
      </div>
    </footer>
  </div>
</template>

<script setup lang="ts">
import { useI18n } from "vue-i18n";
import { useRouter } from "vue-router";
import { useAuthStore } from "@/stores/auth";
import { useDraftStore } from "@/stores/draft";
import { useConfirmStore } from "@/stores/confirm";
import LocaleSwitcher from "./LocaleSwitcher.vue";
import AuthorCredit from "@/components/ui/AuthorCredit.vue";
const { t } = useI18n();
const router = useRouter();
const auth = useAuthStore();
const draftStore = useDraftStore();
const confirm = useConfirmStore();
async function logout() {
  const ok = await confirm.ask({
    title: t("confirm.logoutTitle"),
    message: t("confirm.logoutMessage"),
    confirmText: t("confirm.logoutConfirm"),
    cancelText: t("confirm.cancel"),
  });
  if (!ok) return;
  auth.logout();
  draftStore.clear();
  router.push("/login");
}
</script>
