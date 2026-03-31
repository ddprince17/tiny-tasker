import { fileURLToPath, URL } from "node:url";
import tailwindcss from "@tailwindcss/vite";
import vue from "@vitejs/plugin-vue";
import { defineConfig } from "vite";

const mainEntry = fileURLToPath(new URL("./src/main.ts", import.meta.url));
const outputDirectory = fileURLToPath(new URL("../wwwroot/dist", import.meta.url));

export default defineConfig({
  plugins: [vue(), tailwindcss()],
  build: {
    emptyOutDir: true,
    outDir: outputDirectory,
    assetsDir: ".",
    rollupOptions: {
      input: mainEntry,
      output: {
        entryFileNames: "app.js",
        chunkFileNames: "[name].js",
        assetFileNames: (assetInfo) => assetInfo.name === "style.css" ? "app.css" : "[name][extname]"
      }
    }
  }
});
