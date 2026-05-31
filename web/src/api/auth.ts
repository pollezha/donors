import { api } from "./client";

export async function login(loginValue: string, password: string) {
  const r = await api.post("/auth/login", { login: loginValue, password });
  return {
    token: r.data.token as string,
    expiresAt: new Date(r.data.expiresAt as string),
  };
}
