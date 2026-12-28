import { z } from 'zod'
import { sourceSchema, subjectSchema } from './exam-schema.ts'
import { studyStateSchema } from './study-state.ts'
import { taskSchema } from './task-schema.ts'
import { topicChoiceSchema } from './topic-schema.ts'
import { ticketSchema } from './ticket-schema.ts'

const doubtSchema = z.object({
  number: z.int(),
  text: z.string(),
  reply: z.object({
    paragraphs: z.array(z.string()),
    sources: z.array(sourceSchema),
    web: z.array(
      z.object({
        statement: z.string(),
        url: z.url({ protocol: /^https$/v }),
        quote: z.string(),
        section: z.string().nullable(),
      }),
    ),
  }),
})

const recordSummarySchema = z.object({
  id: z.string(),
  finishedAt: z.coerce.date(),
  mode: z.enum(['mock', 'practice']),
  subject: subjectSchema,
  outOfTen: z.number(),
  hasMistakes: z.boolean(),
})

export const sessionViewSchema = z.object({
  state: studyStateSchema,
  doubts: z.array(doubtSchema),
  records: z.array(recordSummarySchema),
  tickets: z.array(ticketSchema),
  tasks: z.array(taskSchema),
  topics: z.array(topicChoiceSchema),
  decks: z.array(z.object({ subject: subjectSchema, total: z.int(), due: z.int() })),
})

export type Doubt = z.infer<typeof doubtSchema>
export type RecordSummary = z.infer<typeof recordSummarySchema>
export type SessionView = z.infer<typeof sessionViewSchema>
