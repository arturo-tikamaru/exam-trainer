import type { Point, Sketch, Stroke } from 'contract/sketch-schema.ts'
import { along } from './sketch-geometry.ts'

export interface Line {
  readonly name: string
  readonly color: string
  readonly stroke: Stroke
}

interface Label extends Line, Point {
  readonly width: number
}

export const labelHeight = 18
const letterWidth = 5.9
const capitalExtraWidth = 2.6
const labelPadding = 24
const gap = 7
const edgeGap = 3
const middle = 0.5
const shares = [middle, middle / 2, 1 - middle / 2, 0, 1]
const sampleCount = 24
const samples = Array.from({ length: sampleCount + 1 }, (_, index) => index / sampleCount)
const coverCost = 120
const overlapCost = 5
const offCenterCost = 30

const overlap = (one: Label, other: Label): number =>
  Math.max(0, Math.min(one.x + one.width, other.x + other.width) - Math.max(one.x, other.x)) *
  Math.max(0, labelHeight - Math.abs(one.y - other.y))

const isCovering = (label: Label, { x, y }: Point, margin: number): boolean =>
  Math.abs(x - label.x - label.width / 2) < label.width / 2 + margin &&
  Math.abs(y - label.y - labelHeight / 2) < labelHeight / 2 + margin

const optionsFor = ({ width, height }: Sketch, line: Line): Label[] => {
  const { length: capitals } = line.name.replaceAll(/[^A-Z]/gv, '')
  const labelWidth = line.name.length * letterWidth + capitals * capitalExtraWidth + labelPadding
  const offsets = [
    { dx: -labelWidth / 2, dy: -labelHeight - gap },
    { dx: -labelWidth / 2, dy: gap },
    { dx: gap * 2, dy: -labelHeight / 2 },
    { dx: -labelWidth - gap * 2, dy: -labelHeight / 2 },
    { dx: -labelWidth / 2, dy: -labelHeight * 2 - gap },
    { dx: -labelWidth / 2, dy: labelHeight + gap },
  ]
  return shares.flatMap((share) => {
    const { x, y } = along(line.stroke, share)
    return offsets.map(({ dx, dy }) => ({
      ...line,
      width: labelWidth,
      x: Math.max(edgeGap, Math.min(width - labelWidth - edgeGap, x + dx)),
      y: Math.max(edgeGap, Math.min(height - labelHeight - edgeGap, y + dy)),
    }))
  })
}

export const placeLabels = (sketch: Sketch, lines: readonly Line[]): Label[] => {
  const points = lines.flatMap(({ stroke }) =>
    samples.map((share) => ({ stroke, point: along(stroke, share) })),
  )
  return lines.reduce<Label[]>((placed, line) => {
    const center = along(line.stroke, middle)
    const costOf = (label: Label): number => {
      const overlapped = placed.reduce((sum, other) => sum + overlap(label, other), 0)
      const covered = points.filter(({ stroke, point }) =>
        isCovering(label, point, stroke === label.stroke ? 2 : gap),
      )
      const away = Math.hypot(label.x + label.width / 2 - center.x, label.y - center.y)
      return overlapped * overlapCost + covered.length * coverCost + away / offCenterCost
    }
    const [best] = optionsFor(sketch, line)
      .map((label) => ({ label, cost: costOf(label) }))
      .toSorted((one, other) => one.cost - other.cost)
    return best === undefined ? placed : [...placed, best.label]
  }, [])
}
