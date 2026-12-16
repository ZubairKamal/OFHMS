import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig, loadEnv } from 'vite'

// Legacy WebForms app runs on IIS Express (VWDPort 50133).
// Dev server proxies API calls and RDLC report pages to it.
export default defineConfig(({ mode, command }) => {
  const env = loadEnv(mode, process.cwd(), '')
  const apiTarget = env.VITE_LEGACY_ORIGIN || 'http://localhost:50133'

  return {
    // Prod build is served by IIS from the site-root /app folder; dev stays at /.
    base: command === 'build' ? '/app/' : '/',
    plugins: [react(), tailwindcss()],
    // Build straight into the IIS site root so it can serve the SPA.
    build: {
      outDir: '../app',
      emptyOutDir: true,
    },
    server: {
      proxy: {
        '/api': { target: apiTarget, changeOrigin: true },
        '/Report.aspx': { target: apiTarget, changeOrigin: true },
      },
    },
  }
})
