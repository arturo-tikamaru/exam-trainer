import type { ReactElement } from 'react'
import { Button } from '../components/arc/button/button.tsx'
import styles from './submit-bar.module.css'

const blankWarning = (count: number): string => {
  if (count === 0) return 'Has contestado todas.'
  return count === 1 ? 'Te queda 1 en blanco.' : `Te quedan ${count} en blanco.`
}

export const SubmitBar = (props: {
  readonly blankCount: number
  readonly isConfirming: boolean
  readonly isFirst: boolean
  readonly nextLabel: string
  readonly onBack: () => void
  readonly onNext: () => void
  readonly onSubmit: () => void
}): ReactElement => (
  <footer className={styles.bar}>
    <Button variant="secondary" size="lg" disabled={props.isFirst} onClick={props.onBack}>
      Anterior
    </Button>
    {props.isConfirming ? (
      <div className={styles.confirm} role="status">
        <span>{blankWarning(props.blankCount)}</span>
        <Button size="lg" onClick={props.onSubmit}>
          Entregar ya
        </Button>
      </div>
    ) : (
      <Button size="lg" onClick={props.onNext}>
        {props.nextLabel}
      </Button>
    )}
  </footer>
)
