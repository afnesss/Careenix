import { defineConfig, loadEnv } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '')

  return {
    plugins: [react(), tailwindcss()],
    server: {
      port: Number(env.CLIENT_PORT) || 3330,
      proxy: {
        '/api': {
          target: env.API_PROXY_TARGET || 'http://localhost:5103',
          changeOrigin: true,
        },
      },
    },
  }
})
