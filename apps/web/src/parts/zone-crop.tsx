import type { ReactElement } from 'react'
import type { EndResult, Stroke, Zone } from 'contract/sketch-schema.ts'
import { along, bandOf, distance, shareOf } from './sketch-geometry.ts'
import { SketchLine, SketchPhoto, type Photo } from './sketch-photo.tsx'
import styles from './zone-review.module.css'

const Difference = ({
  end: { marked, expected, problem },
  stroke,
}: {
  readonly end: EndResult
  readonly stroke: Stroke
}): ReactElement | null => {
  const share = shareOf(stroke, expected)
  if (problem === null || distance(along(stroke, share), expected) > 1) return null
  const isExcess = share >= 0 && share <= 1
  return (
    <line
      className={isExcess ? styles.excess : styles.lacking}
      x1={marked.x}
      y1={marked.y}
      x2={expected.x}
      y2={expected.y}
    />
  )
}

export const ZoneCrop = ({
  photo,
  zone: { name, color, sea, land },
  viewBox,
  title,
  stroke,
  ends = [],
}: {
  readonly photo: Photo
  readonly zone: Zone
  readonly viewBox: string
  readonly title: string
  readonly stroke: Stroke
  readonly ends?: readonly EndResult[]
}): ReactElement => (
  <figure>
    <SketchPhoto photo={photo} viewBox={viewBox} role="img" aria-label={`${name}: ${title}`}>
      {[sea, land].map((edge) => {
        const { points, width } = bandOf(photo.sketch, edge)
        return (
          <polyline
            key={edge.limit}
            className={styles.band}
            stroke={color}
            points={points}
            strokeWidth={width}
          />
        )
      })}
      <SketchLine stroke={stroke} color={color} />
      {ends.map((end) => (
        <Difference key={`${end.marked.x} ${end.marked.y}`} end={end} stroke={stroke} />
      ))}
    </SketchPhoto>
    <figcaption>{title}</figcaption>
  </figure>
)
