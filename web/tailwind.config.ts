import type { Config } from "tailwindcss";
export default {
  content: ["./index.html", "./src/**/*.{vue,ts,tsx}"],
  theme: {
    extend: {
      fontFamily: {
        sans: ["'Plus Jakarta Sans Variable'", "ui-sans-serif", "system-ui", "sans-serif"],
      },
      colors: {
        // оверлей-градиент и pills используют neutral; цена — emerald
        priceGreen: "#16a34a",
        accent: "#059669",
      },
      boxShadow: {
        card: "0 1px 2px rgb(0 0 0 / 0.04), 0 8px 24px -12px rgb(0 0 0 / 0.12)",
      },
      aspectRatio: { "4/3": "4 / 3", "3/4": "3 / 4" },
    },
  },
  plugins: [],
} satisfies Config;
