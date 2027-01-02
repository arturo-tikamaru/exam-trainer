import { z } from 'zod'

export const pointSchema = z.object({ x: z.number(), y: z.number() })

export const strokeSchema = z.object({ from: pointSchema, to: pointSchema })

const edgeSchema = z.object({
  limit: z.string(),
  towardSea: z.number().nullable(),
  towardLand: z.number().nullable(),
})

export const sketchSchema = z.object({
  width: z.int().positive(),
  height: z.int().positive(),
  limits: z.array(
    z.object({ id: z.string(), name: z.string(), points: z.array(pointSchema).min(2) }),
  ),
  zones: z
    .array(
      z.object({
        id: z.string(),
        name: z.string(),
        color: z.string(),
        solution: strokeSchema,
        sea: edgeSchema,
        land: edgeSchema,
      }),
    )
    .min(1),
})

const endResultSchema = z.object({
  marked: pointSchema,
  expected: pointSchema,
  problem: z.string().nullable(),
})

export const zoneResultSchema = z.object({
  zoneId: z.string(),
  verdict: z.enum(['right', 'close', 'wrong', 'missing']),
  sea: endResultSchema.nullable(),
  land: endResultSchema.nullable(),
})

export type Point = z.infer<typeof pointSchema>
export type Stroke = z.infer<typeof strokeSchema>
export type Edge = z.infer<typeof edgeSchema>
export type Sketch = z.infer<typeof sketchSchema>
export type Zone = Sketch['zones'][number]
export type EndResult = z.infer<typeof endResultSchema>
export type ZoneResult = z.infer<typeof zoneResultSchema>
