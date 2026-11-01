import { QueryClientProvider } from '@tanstack/react-query'
import { StrictMode, type CSSProperties } from 'react'
import { createRoot } from 'react-dom/client'
import '@fontsource-variable/epilogue'
import './index.css'
import '@/shared/i18n'
import App from './App.tsx'
import { queryClient } from '@/shared/api/queryClient'
import { ThemeProvider } from '@/shared/theme'
import { Toaster } from 'sonner'

const toasterStyle = {
  '--normal-bg': 'var(--c-surface)',
  '--normal-text': 'var(--c-text)',
  '--normal-border': 'var(--c-border)',
  '--border-radius': '0.8rem',
  '--success-bg': 'var(--c-surface)',
  '--success-text': 'var(--c-success)',
  '--error-bg': 'var(--c-surface)',
  '--error-text': 'var(--c-error)',
} as CSSProperties

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <ThemeProvider>
      <QueryClientProvider client={queryClient}>
        <App />
        <Toaster
          position="top-right"
          richColors
          style={toasterStyle}
        />
      </QueryClientProvider>
    </ThemeProvider>
  </StrictMode>,
)
