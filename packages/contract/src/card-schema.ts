import { z } from 'zod'
import { sourceSchema } from './exam-schema.ts'

export const cardSchema = z.object({
  id: z.string().min(1),
  front: z.string().min(1),
  back: z.string().min(1),
  source: sourceSchema,
  image: z.string().nullable(),
})
