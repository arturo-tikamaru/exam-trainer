import type { KeyboardEvent, ReactElement } from 'react'
import type { Point, Stroke } from 'contract/sketch-schema.ts'
import styles from './sketch-form.module.css'

const ends = ['from', 'to'] as const
const radius = 7
const step = 2
const longStep = 10
const directions: Readonly<Record<string, Point>> = {
  ArrowLeft: { x: -1, y: 0 },
  ArrowRight: { x: 1, y: 0 },
  ArrowUp: { x: 0, y: -1 },
  ArrowDown: { x: 0, y: 1 },
}

export const SketchHandles = ({
  name,
  color,
  stroke,
  onMove,
}: {
  readonly name: string
  readonly color: string
  readonly stroke: Stroke
  readonly onMove: (stroke: Stroke) => void
}): ReactElement => {
  const nudge =
    (end: keyof Stroke) =>
    (event: KeyboardEvent): void => {
      const { [event.key]: direction } = directions
      if (direction === undefined) return
      event.preventDefault()
      const length = event.shiftKey ? longStep : step
      const { [end]: tip } = stroke
      onMove({
        ...stroke,
        [end]: { x: tip.x + direction.x * length, y: tip.y + direction.y * length },
      })
    }
  return (
    <>
      {ends.map((end, index) => (
        <circle
          key={end}
          className={styles.handle}
          tabIndex={0}
          role="button"
          aria-label={`${name}, punta ${index + 1}. Muévela con las flechas`}
          cx={stroke[end].x}
          cy={stroke[end].y}
          r={radius}
          fill={color}
          onKeyDown={nudge(end)}
        />
      ))}
    </>
  )
}
