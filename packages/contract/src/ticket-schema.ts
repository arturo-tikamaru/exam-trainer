import { z } from 'zod'
import { sourceSchema, subjectSchema } from './exam-schema.ts'

const contentSchema = z.object({ prompt: z.string(), answers: z.array(z.string()) })

const messageSchema = z.object({
  isFromStudent: z.boolean(),
  text: z.string(),
  evidence: sourceSchema.nullable(),
  change: z.object({ before: contentSchema, after: contentSchema }).nullable(),
})

export const ticketSchema = z.object({
  id: z.string(),
  openedAt: z.coerce.date(),
  closedAt: z.coerce.date().nullable(),
  subject: subjectSchema,
  targetId: z.string(),
  title: z.string(),
  messages: z.array(messageSchema),
})

export type Content = z.infer<typeof contentSchema>
export type TicketMessage = z.infer<typeof messageSchema>
