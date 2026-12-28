import type { ReactElement } from 'react'
import { Button } from '../components/arc/button/button.tsx'
import { useUpdate } from '../use-update.ts'
import styles from './update-notice.module.css'

const messages = {
  found: 'Hay una versión nueva',
  installing: 'Actualizando, no cierres la ventana',
  failed: 'No se ha podido actualizar',
}

export const UpdateNotice = (): ReactElement | null => {
  const { progress, install } = useUpdate()
  if (progress !== 'found' && progress !== 'installing' && progress !== 'failed') return null
  return (
    <aside className={styles.notice} aria-live="polite">
      <p>{messages[progress]}</p>
      {progress === 'installing' ? null : (
        <Button size="sm" onClick={install}>
          {progress === 'failed' ? 'Probar otra vez' : 'Actualizar'}
        </Button>
      )}
    </aside>
  )
}
