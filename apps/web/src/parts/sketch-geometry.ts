import type { Edge, Point, Sketch, Stroke } from 'contract/sketch-schema.ts'

const openMargin = 60
const cropPadding = 25
const minCropWidth = 150
const cropRatio = 1.6

interface Band {
  readonly points: string
  readonly width: number
}

export const distance = (one: Point, other: Point): number =>
  Math.hypot(one.x - other.x, one.y - other.y)

export const along = ({ from, to }: Stroke, share: number): Point => ({
  x: from.x + (to.x - from.x) * share,
  y: from.y + (to.y - from.y) * share,
})

export const shareOf = ({ from, to }: Stroke, { x, y }: Point): number => {
  const length = distance(from, to)
  if (length === 0) return 0
  return ((x - from.x) * (to.x - from.x) + (y - from.y) * (to.y - from.y)) / length ** 2
}

export const distanceTo = (stroke: Stroke, point: Point): number =>
  distance(along(stroke, Math.max(0, Math.min(1, shareOf(stroke, point)))), point)

export const bandOf = ({ limits }: Sketch, edge: Edge): Band => {
  const line = limits.find(({ id }) => id === edge.limit)?.points ?? []
  const towardSea = edge.towardSea ?? openMargin
  const towardLand = edge.towardLand ?? openMargin
  const shift = (towardSea - towardLand) / 2
  const shifted = line.map((point, index) => {
    const before = line[index - 1] ?? point
    const after = line[index + 1] ?? point
    const length = distance(before, after)
    const x = point.x - ((after.y - before.y) / length) * shift
    const y = point.y + ((after.x - before.x) / length) * shift
    return `${x},${y}`
  })
  return { points: shifted.join(' '), width: towardSea + towardLand }
}

export const cropOf = ({ width, height }: Sketch, strokes: readonly Stroke[]): string => {
  const points = strokes.flatMap(({ from, to }) => [from, to])
  const xs = points.map(({ x }) => x)
  const ys = points.map(({ y }) => y)
  const [left, right] = [Math.min(...xs) - cropPadding, Math.max(...xs) + cropPadding]
  const [top, bottom] = [Math.min(...ys) - cropPadding, Math.max(...ys) + cropPadding]
  const wanted = Math.max(minCropWidth, right - left, (bottom - top) * cropRatio)
  const cropWidth = Math.min(width, height * cropRatio, wanted)
  const cropHeight = cropWidth / cropRatio
  const x = Math.max(0, Math.min(width - cropWidth, (left + right - cropWidth) / 2))
  const y = Math.max(0, Math.min(height - cropHeight, (top + bottom - cropHeight) / 2))
  return `${x} ${y} ${cropWidth} ${cropHeight}`
}
