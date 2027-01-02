import type { Marks } from 'contract/answer-schema.ts'
import type { Point, Sketch, Stroke } from 'contract/sketch-schema.ts'
import { distance, distanceTo } from './sketch-geometry.ts'

type Draft =
  | { readonly kind: 'drawing'; readonly stroke: Stroke; readonly isPressed: boolean }
  | {
      readonly kind: 'moving'
      readonly stroke: Stroke
      readonly end: keyof Stroke
      readonly grip: Point
    }

export interface Marking {
  readonly marks: Marks
  readonly active: string
  readonly draft?: Draft
}

export interface Pointer extends Point {
  readonly unitsPerPixel: number
}

const gripPixels = 22
const strokePixels = 12
const minPixels = 12

const isReached = (units: number, pixels: number, { unitsPerPixel }: Pointer): boolean =>
  units <= pixels * unitsPerPixel

export const start = ({ zones }: Sketch, marks: Marks, fallback?: string): Marking => ({
  marks,
  active: zones.find(({ id }) => !(id in marks))?.id ?? fallback ?? zones[0]?.id ?? '',
})

const finish = (sketch: Sketch, { marks, active }: Marking, stroke: Stroke): Marking =>
  start(sketch, { ...marks, [active]: stroke }, active)

const pick = ({ marks, active }: Marking, pointer: Pointer): Marking => {
  const [nearest] = Object.entries(marks)
    .map(([id, stroke]) => ({ id, away: distanceTo(stroke, pointer) }))
    .toSorted((one, other) => one.away - other.away)
  const isNear = nearest !== undefined && isReached(nearest.away, strokePixels, pointer)
  return { marks, active: isNear ? nearest.id : active }
}

export const press = (sketch: Sketch, state: Marking, pointer: Pointer): Marking => {
  const { marks, active, draft } = state
  const point = { x: pointer.x, y: pointer.y }
  if (draft?.kind === 'drawing') {
    const {
      stroke: { from },
    } = draft
    return isReached(distance(from, point), minPixels, pointer)
      ? state
      : finish(sketch, state, { from, to: point })
  }
  const { [active]: stroke } = marks
  if (stroke === undefined)
    return {
      marks,
      active,
      draft: { kind: 'drawing', stroke: { from: point, to: point }, isPressed: true },
    }
  const end = distance(point, stroke.from) <= distance(point, stroke.to) ? 'from' : 'to'
  const { [end]: tip } = stroke
  const grip = { x: tip.x - point.x, y: tip.y - point.y }
  return isReached(Math.hypot(grip.x, grip.y), gripPixels, pointer)
    ? { marks, active, draft: { kind: 'moving', stroke, end, grip } }
    : pick(state, pointer)
}

export const move = (state: Marking, { x, y }: Pointer): Marking => {
  const { draft } = state
  if (draft === undefined) return state
  const { stroke } = draft
  if (draft.kind === 'drawing')
    return { ...state, draft: { ...draft, stroke: { from: stroke.from, to: { x, y } } } }
  const moved = { x: x + draft.grip.x, y: y + draft.grip.y }
  return { ...state, draft: { ...draft, stroke: { ...stroke, [draft.end]: moved } } }
}

export const release = (sketch: Sketch, state: Marking, pointer: Pointer): Marking => {
  const { marks, active, draft } = state
  if (draft === undefined) return state
  if (draft.kind === 'moving') return { marks: { ...marks, [active]: draft.stroke }, active }
  const {
    stroke: { from },
  } = draft
  const isClick = isReached(distance(from, pointer), minPixels, pointer)
  if (!draft.isPressed || isClick) return { ...state, draft: { ...draft, isPressed: false } }
  return finish(sketch, state, { from, to: { x: pointer.x, y: pointer.y } })
}
