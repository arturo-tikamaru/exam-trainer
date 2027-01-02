import { useEffect, useState, type PointerEvent, type ReactElement } from 'react'
import type { Marks } from 'contract/answer-schema.ts'
import type { Stroke } from 'contract/sketch-schema.ts'
import { move, press, release, start, type Marking, type Pointer } from './marking.ts'
import { SketchHandles } from './sketch-handles.tsx'
import { SketchLabels, SketchLine, SketchPhoto, type Photo } from './sketch-photo.tsx'
import styles from './sketch-form.module.css'
import { ZoneList } from './zone-list.tsx'

const restingOpacity = 0.75

export const SketchForm = ({
  photo,
  marks,
  onChange,
}: {
  readonly photo: Photo
  readonly marks: Marks
  readonly onChange: (marks: Marks) => void
}): ReactElement => {
  const { sketch } = photo
  const [state, setState] = useState(() => start(sketch, marks))
  const { active, draft } = state
  const isDrawing = draft?.kind === 'drawing'
  const shown: Marks =
    draft === undefined ? state.marks : { ...state.marks, [active]: draft.stroke }
  const lines = sketch.zones
    .flatMap(({ id, name, color }) => {
      const { [id]: stroke } = shown
      return stroke === undefined ? [] : [{ id, name, color, stroke }]
    })
    .toSorted((one, other) => Number(one.id === active) - Number(other.id === active))
  const activeLine = lines.find(({ id }) => id === active)

  const apply = (next: Marking): void => {
    setState(next)
    if (next.marks !== state.marks) onChange(next.marks)
  }
  const handle =
    (react: (pointer: Pointer) => Marking) =>
    (event: PointerEvent<SVGSVGElement>): void => {
      const box = event.currentTarget.getBoundingClientRect()
      const unitsPerPixel = sketch.width / box.width
      const x = Math.max(0, Math.min(sketch.width, (event.clientX - box.left) * unitsPerPixel))
      const y = Math.max(0, Math.min(sketch.height, (event.clientY - box.top) * unitsPerPixel))
      apply(react({ x, y, unitsPerPixel }))
    }

  useEffect(() => {
    if (!isDrawing) return undefined
    const cancel = ({ key }: KeyboardEvent): void => {
      if (key === 'Escape') setState(({ marks: kept }) => ({ marks: kept, active }))
    }
    addEventListener('keydown', cancel)
    return () => {
      removeEventListener('keydown', cancel)
    }
  }, [isDrawing, active])

  return (
    <div className={styles.table}>
      <SketchPhoto
        photo={photo}
        role="group"
        aria-label="Foto para señalar las zonas"
        data-drawing={active in state.marks ? undefined : true}
        style={{ touchAction: 'none' }}
        onPointerDown={(event) => {
          event.currentTarget.setPointerCapture(event.pointerId)
          handle((pointer) => press(sketch, state, pointer))(event)
        }}
        onPointerMove={draft === undefined ? undefined : handle((pointer) => move(state, pointer))}
        onPointerUp={handle((pointer) => release(sketch, state, pointer))}
        onPointerCancel={() => {
          setState({ marks: state.marks, active })
        }}
      >
        {lines.map(({ id, color, stroke }) => (
          <g key={id} opacity={id === active || activeLine === undefined ? 1 : restingOpacity}>
            <SketchLine stroke={stroke} color={color} />
          </g>
        ))}
        {activeLine === undefined ? null : (
          <SketchHandles
            {...activeLine}
            onMove={(stroke: Stroke) => {
              apply({ marks: { ...state.marks, [active]: stroke }, active })
            }}
          />
        )}
        <SketchLabels sketch={sketch} lines={lines} />
      </SketchPhoto>
      <ZoneList sketch={sketch} marking={state} onChange={apply} />
    </div>
  )
}
