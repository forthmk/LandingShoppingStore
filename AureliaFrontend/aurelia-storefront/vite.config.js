import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'
import { defineConfig } from 'vite'

// Without its API address a hosted build would call localhost on the shopper's own computer, so stop the build instead.
if (process.env.VERCEL && !/^https:\/\/[^/]+\/api\/?$/.test(process.env.VITE_API_BASE_URL ?? '')) {
  throw new Error('Set VITE_API_BASE_URL in Vercel to the Azure API address, such as https://your-api.azurewebsites.net/api')
}

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: { port: 5173 },
})
