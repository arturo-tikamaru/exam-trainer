import type { ReactElement, ReactNode } from 'react'
import type { Diagram } from 'contract/diagram-schema.ts'
import type { Subject } from 'contract/exam-schema.ts'
import styles from './diagram-picture.module.css'

export interface Picture {
  readonly subject: Subject
  readonly image: string
  readonly diagram: Diagram
}

const tipSize = 4
const full = 100

const percent = (part: number, whole: number): string => `${(part / whole) * full}%`

export const DiagramPicture = ({
  picture: { subject, image, diagram },
  renderBox,
}: {
  readonly picture: Picture
  readonly renderBox: (id: string, number: number) => ReactNode
}): ReactElement => {
  const { width, height, boxWidth, boxHeight, boxes } = diagram
  return (
    <div className={styles.scroller}>
      <div className={styles.picture}>
        <img src={`/api/images/${subject}/${image}`} alt="Esquema de la pregunta" />
        <svg viewBox={`0 0 ${width} ${height}`} aria-hidden="true">
          {boxes.map(({ id, x, y, target }) => (
            <g key={id}>
              <line
                x1={Math.max(x, Math.min(target.x, x + boxWidth))}
                y1={y + boxHeight / 2}
                x2={target.x}
                y2={target.y}
              />
              <circle cx={target.x} cy={target.y} r={tipSize} />
            </g>
          ))}
        </svg>
        {boxes.map(({ id, x, y }, index) => (
          <div
            key={id}
            className={styles.box}
            style={{
              left: percent(x, width),
              top: percent(y, height),
              width: percent(boxWidth, width),
              height: percent(boxHeight, height),
            }}
          >
            {renderBox(id, index + 1)}
          </div>
        ))}
      </div>
    </div>
  )
}
