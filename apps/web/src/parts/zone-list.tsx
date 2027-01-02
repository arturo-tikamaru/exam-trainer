import type { ReactElement } from 'react'
import type { Sketch } from 'contract/sketch-schema.ts'
import type { Marking } from './marking.ts'
import styles from './zone-list.module.css'

const hintFor = ({ active, marks, draft }: Marking): string => {
  if (draft?.kind === 'drawing') return 'Ahora pulsa donde acaba.'
  return active in marks
    ? 'Arrastra una punta para corregirla. Para cambiar otra zona, pulsa su nombre.'
    : 'Pulsa en la foto donde empieza y luego donde acaba.'
}

export const ZoneList = ({
  sketch: { zones },
  marking,
  onChange,
}: {
  readonly sketch: Sketch
  readonly marking: Marking
  readonly onChange: (marking: Marking) => void
}): ReactElement => {
  const { active, marks } = marking
  return (
    <aside className={styles.side}>
      <div className={styles.hint} aria-live="polite">
        <h2>{zones.find(({ id }) => id === active)?.name}</h2>
        <p>{hintFor(marking)}</p>
      </div>
      <ul>
        {zones.map(({ id, name, color }) => (
          <li key={id}>
            <button
              type="button"
              className={styles.zone}
              aria-pressed={id === active}
              onClick={() => {
                onChange({ marks, active: id })
              }}
            >
              <i style={{ background: color }} />
              {name}
              {id in marks ? null : <small>Sin marcar</small>}
            </button>
            {id in marks ? (
              <button
                type="button"
                className={styles.remove}
                aria-label={`Borrar ${name}`}
                onClick={() => {
                  const { [id]: _, ...others } = marks
                  onChange({ marks: others, active: id })
                }}
              >
                ×
              </button>
            ) : null}
          </li>
        ))}
      </ul>
    </aside>
  )
}
