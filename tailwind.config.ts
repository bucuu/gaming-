import type { Config } from "tailwindcss";

export default {
  content: ["./index.html", "./src/**/*.{ts,tsx}"],
  theme: {
    extend: {
      colors: {
        brand: {
          purple: "#7C3AED",
          indigo: "#4F46E5",
          gold: "#F59E0B",
          emerald: "#10B981",
          rose: "#F43F5E",
        },
      },
    },
  },
} satisfies Config;
