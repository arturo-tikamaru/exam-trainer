import type { ReactElement } from 'react'
import type { ActiveState } from '../../shared/study-state.ts'
import styles from './ticket-form.module.css'

interface Target {
  readonly id: string
  readonly label: string
}

export const reportTargets = (
  paused: ActiveState,
): { readonly targets: readonly Target[]; readonly current: string } => {
  if (paused.name === 'studying-cards') {
    const { queue } = paused
    const [card] = queue
    if (card === undefined) return { targets: [], current: '' }
    return { targets: [{ id: card.id, label: `Tarjeta: ${card.front}` }], current: card.id }
  }
  if (paused.name !== 'answering' && paused.name !== 'practicing' && paused.name !== 'reviewing')
    return { targets: [], current: '' }
  const {
    exam: { questions },
  } = paused
  const targets = questions.map(({ id, prompt }, index) => ({
    id,
    label: `Pregunta ${index + 1}: ${prompt}`,
  }))
  const position = paused.name === 'reviewing' ? 0 : paused.position
  return { targets, current: questions.at(position)?.id ?? '' }
}

export const ReportTarget = ({
  targets,
  value,
  onChange,
}: {
  readonly targets: readonly Target[]
  readonly value: string
  readonly onChange: (id: string) => void
}): ReactElement => (
  <label className={styles.target}>
    ¿Dónde está el error?
    <select
      value={value}
      onChange={(event) => {
        onChange(event.target.value)
      }}
    >
      {targets.map(({ id, label }) => (
        <option key={id} value={id}>
          {label}
        </option>
      ))}
    </select>
  </label>
)
