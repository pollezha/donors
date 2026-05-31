<template>
  <div class="min-h-screen grid place-items-center bg-neutral-100 px-4 py-12">
    <div class="w-full max-w-sm flex flex-col items-stretch gap-4">
      <form
        class="rounded-2xl bg-white shadow-card p-8 space-y-5"
        @submit.prevent="submit"
      >
        <h1 class="text-2xl font-semibold tracking-tight">Donors</h1>

        <label class="block">
          <span class="text-sm font-medium text-neutral-700">Login</span>
          <input
            v-model="loginValue" required autocomplete="username"
            class="mt-1 w-full rounded-lg border border-neutral-300 px-3 py-2 text-sm focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 transition-shadow"
          />
        </label>

        <label class="block">
          <span class="text-sm font-medium text-neutral-700">Password</span>
          <input
            v-model="password" type="password" required autocomplete="current-password"
            class="mt-1 w-full rounded-lg border border-neutral-300 px-3 py-2 text-sm focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 transition-shadow"
          />
        </label>

        <p v-if="error" class="text-sm text-red-600">{{ error }}</p>

        <button
          type="submit" :disabled="loading"
          class="w-full rounded-lg bg-neutral-900 text-white px-3.5 py-2 text-sm font-medium hover:bg-neutral-800 transition-colors focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900/70 focus-visible:ring-offset-1 disabled:opacity-50 min-h-[40px]"
        >
          {{ loading ? "..." : "Sign in" }}
        </button>
      </form>

      <AuthorCredit />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from "vue";
import { useRouter } from "vue-router";
import { login as apiLogin } from "@/api/auth";
import { useAuthStore } from "@/stores/auth";
import AuthorCredit from "@/components/ui/AuthorCredit.vue";

const loginValue = ref("");
const password = ref("");
const error = ref("");
const loading = ref(false);
const router = useRouter();
const auth = useAuthStore();

async function submit() {
  error.value = "";
  loading.value = true;
  try {
    const r = await apiLogin(loginValue.value, password.value);
    auth.setToken(r.token, r.expiresAt);
    await router.push("/");
  } catch (e: any) {
    error.value = e?.response?.status === 401 ? "Wrong login or password" : "Network error";
  } finally {
    loading.value = false;
  }
}
</script>
