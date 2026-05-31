export function decodeJwtExp(token: string): Date | null {
  try {
    const [, payload] = token.split(".");
    if (!payload) return null;
    const json = atob(payload.replace(/-/g, "+").replace(/_/g, "/"));
    const obj = JSON.parse(json);
    if (typeof obj.exp !== "number") return null;
    return new Date(obj.exp * 1000);
  } catch {
    return null;
  }
}
