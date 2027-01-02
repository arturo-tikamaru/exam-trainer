import { useState, type ReactElement } from 'react'
import type { Labels } from 'contract/answer-schema.ts'
import type { BoxResult } from 'contract/diagram-schema.ts'
import SegmentedControl from '../components/arc/segmented-control/segmented-control.tsx'
import { DiagramPicture, type Picture } from './diagram-picture.tsx'
import pictureStyles from './diagram-picture.module.css'
import styles from './diagram-review.module.css'

const views = [
  { value: 'labels', label: 'Tu respuesta' },
  { value: 'solution', label: 'Solución de clase' },
]

export const DiagramReview = ({
  picture,
  labels,
  results,
}: {
  readonly picture: Picture
  readonly labels: Labels
  readonly results: readonly BoxResult[]
}): ReactElement => {
  const hasLabels = Object.keys(labels).length > 0
  const [view, setView] = useState(hasLabels ? 'labels' : 'solution')
  const {
    diagram: { boxes },
  } = picture
  const nameOf = new Map(boxes.map(({ id, name }) => [id, name]))
  const isRight = (id: string): boolean =>
    results.some((result) => result.boxId === id && result.isRight)
  const wrong = boxes
    .map(({ id, name }, index) => ({ id, name, number: index + 1 }))
    .filter(({ id }) => !isRight(id))
  return (
    <section className={styles.review}>
      {hasLabels ? (
        <SegmentedControl label="Qué ver" options={views} value={view} onValueChange={setView} />
      ) : (
        <p>No rellenaste ninguna casilla. Esta es la solución de clase:</p>
      )}
      <DiagramPicture
        picture={picture}
        renderBox={(id, number) => (
          <span className={pictureStyles.answer} data-right={view === 'solution' || isRight(id)}>
            {number}. {view === 'solution' ? nameOf.get(id) : (labels[id] ?? 'Vacía')}
          </span>
        )}
      />
      {hasLabels ? (
        <>
          <h3>
            {boxes.length - wrong.length} de {boxes.length} casillas bien
          </h3>
          <ul>
            {wrong.map(({ id, name, number }) => (
              <li key={id}>
                Casilla {number}: es <strong>{name}</strong>.{' '}
                {labels[id] === undefined ? 'La dejaste vacía.' : `Pusiste «${labels[id]}».`}
              </li>
            ))}
          </ul>
        </>
      ) : null}
    </section>
  )
}
