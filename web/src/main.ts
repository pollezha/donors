import { createApp } from "vue";
import { createPinia } from "pinia";
import App from "./App.vue";
import { router } from "./router";
import { useAuthStore } from "./stores/auth";
import "./styles.css";

const app = createApp(App).use(createPinia()).use(router);
useAuthStore().hydrate();
app.mount("#app");
