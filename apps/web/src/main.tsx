import '@fontsource-variable/geist'
import '@fontsource-variable/inter'
import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './zod-without-eval.ts'
import { App } from './app.tsx'
import { keepError } from './keep-error.ts'
import './components/arc/foundation.css'
import './base.css'

window.addEventListener('error', (event) => {
  keepError(event.error ?? event.message)
})
window.addEventListener('unhandledrejection', (event) => {
  keepError(event.reason)
})

const root = document.getElementById('root')
if (root === null) throw new Error('Missing #root element')
createRoot(root).render(
  <StrictMode>
    <App />
  </StrictMode>,
)
