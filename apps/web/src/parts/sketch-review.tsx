import { useState, type ReactElement } from 'react'
import type { Marks } from 'contract/answer-schema.ts'
import type { ZoneResult } from 'contract/sketch-schema.ts'
import SegmentedControl from '../components/arc/segmented-control/segmented-control.tsx'
import { SketchLabels, SketchLine, SketchPhoto, type Photo } from './sketch-photo.tsx'
import styles from './sketch-review.module.css'
import { ZoneReview } from './zone-review.tsx'

const views = [
  { value: 'marks', label: 'Tu respuesta' },
  { value: 'solution', label: 'Solución de clase' },
]

export const SketchReview = ({
  photo,
  marks,
  results,
}: {
  readonly photo: Photo
  readonly marks: Marks
  readonly results: readonly ZoneResult[]
}): ReactElement => {
  const hasMarks = Object.keys(marks).length > 0
  const [view, setView] = useState(hasMarks ? 'marks' : 'solution')
  const {
    sketch: { zones },
  } = photo
  const lines = zones.flatMap(({ id, name, color, solution }) => {
    const { [id]: marked } = marks
    const stroke = view === 'marks' ? marked : solution
    return stroke === undefined ? [] : [{ name, color, stroke }]
  })
  const { length: rightCount } = results.filter(({ verdict }) => verdict === 'right')
  return (
    <section className={styles.review}>
      {hasMarks ? (
        <SegmentedControl label="Qué ver" options={views} value={view} onValueChange={setView} />
      ) : (
        <p>No señalaste nada en la foto. Esta es la solución de clase:</p>
      )}
      <SketchPhoto photo={photo} role="img" aria-label="Zonas señaladas en la foto">
        {lines.map(({ name, color, stroke }) => (
          <SketchLine key={name} stroke={stroke} color={color} />
        ))}
        <SketchLabels sketch={photo.sketch} lines={lines} />
      </SketchPhoto>
      {hasMarks ? (
        <>
          <h3>
            {rightCount} de {zones.length} zonas bien
          </h3>
          <p>
            La franja de color es el margen de error: si la punta cae dentro, está bien. En rojo, lo
            que sobra; con puntos, lo que falta.
          </p>
          <ul>
            {zones.map((zone) => {
              const result = results.find(({ zoneId }) => zoneId === zone.id)
              return result === undefined ? null : (
                <ZoneReview key={zone.id} photo={photo} zone={zone} result={result} />
              )
            })}
          </ul>
        </>
      ) : null}
    </section>
  )
}
