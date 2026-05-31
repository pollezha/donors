import axios, { type AxiosInstance, type AxiosRequestConfig } from "axios";
import { useAuthStore } from "@/stores/auth";

export function createClient(cfg: AxiosRequestConfig = {}): AxiosInstance {
  const client = axios.create({ baseURL: "/api", ...cfg });

  client.interceptors.request.use((c) => {
    const auth = useAuthStore();
    if (auth.token && !c.url?.endsWith("/auth/login")) {
      c.headers.Authorization = `Bearer ${auth.token}`;
    }
    return c;
  });

  client.interceptors.response.use(
    (r) => r,
    (err) => {
      if (err?.response?.status === 401) {
        const auth = useAuthStore();
        auth.logout();
        if (window.location.pathname !== "/login") window.location.replace("/login");
      }
      return Promise.reject(err);
    },
  );

  return client;
}

export const api = createClient();
