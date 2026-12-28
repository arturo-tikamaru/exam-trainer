import type { ReactElement } from 'react'
import { Button } from '../components/arc/button/button.tsx'
import styles from './submit-bar.module.css'

const blankWarning = (count: number): string => {
  if (count === 0) return 'Has contestado todas'
  return count === 1 ? 'Te queda 1 en blanco' : `Te quedan ${count} en blanco`
}

const warning = (blankCount: number, unsureCount: number): string =>
  unsureCount === 0
    ? `${blankWarning(blankCount)}.`
    : `${blankWarning(blankCount)} y ${unsureCount} con dudas.`

export const SubmitBar = (props: {
  readonly blankCount: number
  readonly unsureCount: number
  readonly canDoubt: boolean
  readonly isAnswered: boolean
  readonly isConfirming: boolean
  readonly isFirst: boolean
  readonly nextLabel: string
  readonly onBack: () => void
  readonly onNext: (isUnsure: boolean) => void
  readonly onSubmit: () => void
}): ReactElement => (
  <footer className={styles.bar}>
    <Button variant="secondary" size="lg" disabled={props.isFirst} onClick={props.onBack}>
      Anterior
    </Button>
    {props.isConfirming ? (
      <div className={styles.confirm} role="status">
        <span>{warning(props.blankCount, props.unsureCount)}</span>
        <Button size="lg" onClick={props.onSubmit}>
          Entregar ya
        </Button>
      </div>
    ) : (
      <div className={styles.next}>
        {props.canDoubt ? (
          <Button
            variant="secondary"
            size="lg"
            disabled={!props.isAnswered}
            onClick={() => {
              props.onNext(true)
            }}
          >
            {props.nextLabel}, con dudas
          </Button>
        ) : null}
        <Button
          size="lg"
          onClick={() => {
            props.onNext(false)
          }}
        >
          {props.nextLabel}
        </Button>
      </div>
    )}
  </footer>
)
