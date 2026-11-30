/// <reference types="vitest/config" />
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// The API runs on https://localhost:7238 (see ClinicSpace.Api/Properties/launchSettings.json).
// In development the browser only talks to this Vite server, which forwards /api calls
// to the API. To the browser, the app and the API are therefore on the same address, so the
// API's sign-in cookie (HttpOnly, Secure, SameSite=Strict) works without any CORS setup.
const apiUrl = 'https://localhost:7238'

export default defineConfig({
  plugins: [react()],
  css: {
    // The NHS.UK stylesheet contains an old Internet Explorer hack ("@media screen\0") that
    // the CSS minifier rejects. errorRecovery skips that one rule instead of failing the build.
    lightningcss: { errorRecovery: true },
  },
  test: {
    environment: 'jsdom',
    setupFiles: './src/test/setup.ts',
  },
  build: {
    // "npm run build" puts the finished app in the API's wwwroot folder, so the API serves it
    // and "dotnet run" alone runs the whole application at https://localhost:7238.
    outDir: '../ClinicSpace.Api/wwwroot',
    emptyOutDir: true,
  },
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      // secure: false -> accept the .NET development certificate, which Node does not trust.
      '/api': { target: apiUrl, changeOrigin: true, secure: false },
      '/health': { target: apiUrl, changeOrigin: true, secure: false },
    },
  },
})
