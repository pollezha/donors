<template>
  <div class="min-h-screen flex flex-col">
    <header class="border-b bg-white sticky top-0 z-30">
      <div class="max-w-6xl mx-auto px-4 py-3 flex items-center gap-3">
        <h1 class="text-xl font-semibold">{{ t("app.title") }}</h1>
        <div class="ml-auto flex items-center gap-2">
          <LocaleSwitcher />
          <button class="text-sm text-neutral-600 hover:text-neutral-900" @click="logout">
            {{ t("app.logout") }}
          </button>
        </div>
      </div>
    </header>
    <main class="flex-1"><slot /></main>
  </div>
</template>

<script setup lang="ts">
import { useI18n } from "vue-i18n";
import { useRouter } from "vue-router";
import { useAuthStore } from "@/stores/auth";
import { useConfirmStore } from "@/stores/confirm";
import LocaleSwitcher from "./LocaleSwitcher.vue";
const { t } = useI18n();
const router = useRouter();
const auth = useAuthStore();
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
  router.push("/login");
}
</script>
