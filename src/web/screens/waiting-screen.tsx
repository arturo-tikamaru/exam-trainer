import type { ReactElement } from 'react'
import { TextShimmer } from '../components/arc/text-shimmer/text-shimmer.tsx'
import styles from './centered-screen.module.css'

export const WaitingScreen = (): ReactElement => (
  <main className={styles.page} aria-live="polite">
    <TextShimmer as="h2">Corrigiendo el desarrollo</TextShimmer>
    <p>El test ya está corregido. El agente compara tu respuesta con los puntos clave.</p>
  </main>
)
