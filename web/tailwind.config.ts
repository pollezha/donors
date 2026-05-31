import type { Config } from "tailwindcss";
export default {
  content: ["./index.html", "./src/**/*.{vue,ts,tsx}"],
  theme: {
    extend: {
      colors: {
        // оверлей-градиент и pills используют neutral; цена — emerald
        priceGreen: "#16a34a",
      },
      aspectRatio: { "4/3": "4 / 3", "3/4": "3 / 4" },
    },
  },
  plugins: [],
} satisfies Config;
