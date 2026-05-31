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
    // Targets default to host ports (8081/8082/8083) for `npm run dev` on the host, and
    // are overridable via env so the dockerized dev service can target service names.
    proxy: {
      "/api/auth": { target: process.env.VITE_AUTH_TARGET || "http://localhost:8081", changeOrigin: true },
      "/api/cards": { target: process.env.VITE_CARDS_TARGET || "http://localhost:8082", changeOrigin: true },
      "/api/photos": { target: process.env.VITE_PHOTOS_TARGET || "http://localhost:8083", changeOrigin: true },
    },
  },
  test: { environment: "jsdom", globals: true, setupFiles: ["src/tests/setup.ts"] },
});
