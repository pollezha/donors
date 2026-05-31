import { defineStore } from "pinia";

interface State {
  token: string | null;
  expiresAt: Date | null;
}

export const useAuthStore = defineStore("auth", {
  state: (): State => ({ token: null, expiresAt: null }),
  getters: {
    isAuthenticated: (s) => s.token !== null && (s.expiresAt?.getTime() ?? 0) > Date.now(),
  },
  actions: {
    setToken(token: string, expiresAt: Date) {
      this.token = token;
      this.expiresAt = expiresAt;
      localStorage.setItem("auth.token", token);
      localStorage.setItem("auth.expiresAt", expiresAt.toISOString());
    },
    logout() {
      this.token = null;
      this.expiresAt = null;
      localStorage.removeItem("auth.token");
      localStorage.removeItem("auth.expiresAt");
    },
    hydrate() {
      const t = localStorage.getItem("auth.token");
      const e = localStorage.getItem("auth.expiresAt");
      if (t && e) {
        this.token = t;
        this.expiresAt = new Date(e);
      }
    },
  },
});
