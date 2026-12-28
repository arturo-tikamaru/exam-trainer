import type { ReactElement } from 'react'
import styles from './centered-screen.module.css'

export const DisconnectedScreen = (): ReactElement => (
  <main className={styles.page} role="alert">
    <h1>La aplicación se ha parado</h1>
    <p>Ábrela otra vez desde el escritorio. Tu examen y tus respuestas están guardados.</p>
  </main>
)
