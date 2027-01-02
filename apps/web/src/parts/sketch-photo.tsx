import type { ReactElement, ReactNode, SVGProps } from 'react'
import type { Subject } from 'contract/exam-schema.ts'
import type { Sketch, Stroke } from 'contract/sketch-schema.ts'
import { labelHeight, placeLabels, type Line } from './sketch-labels.ts'
import styles from './sketch-photo.module.css'

export interface Photo {
  readonly subject: Subject
  readonly image: string
  readonly sketch: Sketch
}

interface SketchPhotoProps extends SVGProps<SVGSVGElement> {
  readonly photo: Photo
  readonly children: ReactNode
}

const dotSize = 4
const dotX = 10
const textX = 18
const baseline = 13

export const SketchLine = ({
  stroke: { from, to },
  color,
}: {
  readonly stroke: Stroke
  readonly color: string
}): ReactElement => {
  const ends = { x1: from.x, y1: from.y, x2: to.x, y2: to.y }
  return (
    <>
      <line className={styles.casing} {...ends} />
      <line className={styles.stroke} stroke={color} {...ends} />
    </>
  )
}

export const SketchLabels = ({
  sketch,
  lines,
}: {
  readonly sketch: Sketch
  readonly lines: readonly Line[]
}): ReactElement => (
  <g className={styles.labels}>
    {placeLabels(sketch, lines).map(({ name, color, x, y, width }) => (
      <g key={name} transform={`translate(${x} ${y})`}>
        <rect width={width} height={labelHeight} rx={labelHeight / 2} />
        <circle cx={dotX} cy={labelHeight / 2} r={dotSize} fill={color} />
        <text x={textX} y={baseline}>
          {name}
        </text>
      </g>
    ))}
  </g>
)

export const SketchPhoto = ({
  photo: { subject, image, sketch },
  children,
  ...svg
}: SketchPhotoProps): ReactElement => (
  <svg className={styles.photo} viewBox={`0 0 ${sketch.width} ${sketch.height}`} {...svg}>
    <image
      href={`/api/images/${subject}/${image}`}
      width={sketch.width}
      height={sketch.height}
      preserveAspectRatio="none"
    />
    {children}
  </svg>
)
