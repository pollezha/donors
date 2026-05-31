import { createApp } from "vue";
import { createPinia } from "pinia";
import App from "./App.vue";
import { router } from "./router";
import { useAuthStore } from "./stores/auth";
import { i18n } from "./i18n";
import "@fontsource-variable/plus-jakarta-sans";
import "./styles.css";

const app = createApp(App).use(createPinia()).use(router).use(i18n);
useAuthStore().hydrate();
app.mount("#app");
