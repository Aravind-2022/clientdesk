import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    proxy: {
      // Same-origin in dev, as it will be on Netlify. Port: check launchSettings.json in Phase 5.
      '/api': { target: 'https://localhost:7000', changeOrigin: true, secure: false },
    },
  },
})