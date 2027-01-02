import { z } from 'zod'
import { pointSchema } from './sketch-schema.ts'

export const diagramSchema = z.object({
  width: z.int().positive(),
  height: z.int().positive(),
  boxWidth: z.number().positive(),
  boxHeight: z.number().positive(),
  boxes: z
    .array(
      z.object({
        id: z.string(),
        name: z.string(),
        x: z.number(),
        y: z.number(),
        target: pointSchema,
      }),
    )
    .min(1),
})

export const boxResultSchema = z.object({ boxId: z.string(), isRight: z.boolean() })

export type Diagram = z.infer<typeof diagramSchema>
export type BoxResult = z.infer<typeof boxResultSchema>
