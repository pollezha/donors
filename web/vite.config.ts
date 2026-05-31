/// <reference types="vitest" />
import { fileURLToPath, URL } from "node:url";
import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";
import { VitePWA } from "vite-plugin-pwa";

export default defineConfig({
  plugins: [
    vue(),
    VitePWA({
      registerType: "autoUpdate",
      includeAssets: ["icon-192.png", "icon-512.png", "apple-touch-icon.png"],
      manifest: {
        name: "Donors",
        short_name: "Donors",
        start_url: "/",
        display: "standalone",
        background_color: "#fafafa",
        theme_color: "#0a0a0a",
        icons: [
          { src: "/icon-192.png", sizes: "192x192", type: "image/png" },
          { src: "/icon-512.png", sizes: "512x512", type: "image/png" },
        ],
      },
    }),
  ],
  resolve: { alias: { "@": fileURLToPath(new URL("./src", import.meta.url)) } },
  server: {
    port: 5173,
    host: "0.0.0.0",
    // The SPA calls relative /api/* paths (axios baseURL is "/api"). In dev the Vite
    // server proxies each /api prefix to its backend service, so there is no CORS and
    // a single origin (localhost:5173) serves both app and API — mirroring nginx in prod.
    // Defaults match the local `dotnet run` / VS Code ports (auth 5175, cards 5241,
    // photos 5257 — see each service's Properties/launchSettings.json). The dockerized
    // dev `web` service overrides them via env (VITE_*_TARGET=auth:8081, cards:8082, ...).
    proxy: {
      "/api/auth": { target: process.env.VITE_AUTH_TARGET || "http://localhost:5175", changeOrigin: true },
      "/api/cards": { target: process.env.VITE_CARDS_TARGET || "http://localhost:5241", changeOrigin: true },
      "/api/photos": { target: process.env.VITE_PHOTOS_TARGET || "http://localhost:5257", changeOrigin: true },
      "/api/dictionaries": { target: process.env.VITE_DICT_TARGET || "http://localhost:5258", changeOrigin: true },
    },
  },
  test: { environment: "jsdom", globals: true, setupFiles: ["src/tests/setup.ts"] },
});
