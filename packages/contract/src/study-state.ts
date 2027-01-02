import { z } from 'zod'
import { answersSchema } from './answer-schema.ts'
import { examResultSchema, guessResultSchema } from './exam-result.ts'
import { cardSchema } from './card-schema.ts'
import { essayGradeSchema, examRequestSchema, examSchema, subjectSchema } from './exam-schema.ts'
import { ticketSchema } from './ticket-schema.ts'

const unsureSchema = z
  .array(z.string())
  .nullish()
  .transform((ids) => ids ?? [])
const taking = {
  exam: examSchema,
  answers: answersSchema,
  position: z.int().min(0),
  unsure: unsureSchema,
}

const activeStateSchema = z.discriminatedUnion('name', [
  z.object({ name: z.literal('choosing') }),
  z.object({ name: z.literal('ready'), request: examRequestSchema, exam: examSchema }),
  z.object({ name: z.literal('answering'), ...taking, endsAt: z.coerce.date() }),
  z.object({ name: z.literal('practicing'), ...taking }),
  z.object({ name: z.literal('grading'), exam: examSchema, answers: answersSchema }),
  z.object({
    name: z.literal('reviewing'),
    exam: examSchema,
    answers: answersSchema,
    grades: z.array(essayGradeSchema),
    result: examResultSchema,
    unsure: unsureSchema,
    guesses: guessResultSchema.nullish().transform((guesses) => guesses ?? null),
  }),
  z.object({ name: z.literal('choosing-cards') }),
  z.object({ name: z.literal('browsing-tickets') }),
  z.object({
    name: z.literal('studying-cards'),
    subject: subjectSchema,
    queue: z.array(cardSchema).min(1),
    isRevealed: z.boolean(),
    learned: z.int().min(0),
  }),
])

const paused = { paused: activeStateSchema, pausedAt: z.coerce.date() }

export const studyStateSchema = z.discriminatedUnion('name', [
  ...activeStateSchema.options,
  z.object({ name: z.literal('writing-report'), ...paused, ticket: ticketSchema.nullable() }),
  z.object({ name: z.literal('checking-report'), ...paused, ticket: ticketSchema }),
])

export type StudyState = z.infer<typeof studyStateSchema>
export type ActiveState = z.infer<typeof activeStateSchema>
export type StateName = StudyState['name']
export type StateNamed<Name extends StateName> = Extract<StudyState, { name: Name }>
export type TakingState = StateNamed<'answering' | 'practicing'>
