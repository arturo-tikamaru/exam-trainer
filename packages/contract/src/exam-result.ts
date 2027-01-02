import { z } from 'zod'
import { zoneResultSchema } from './sketch-schema.ts'

const questionResultSchema = z.object({
  questionId: z.string(),
  outcome: z.enum(['correct', 'wrong', 'blank', 'graded']),
  points: z.number(),
  zones: z.array(zoneResultSchema),
})

export const examResultSchema = z.object({
  questions: z.array(questionResultSchema),
  lostToPenalty: z.number(),
  outOfTen: z.number(),
})

export const guessResultSchema = z.object({
  correct: z.int(),
  wrong: z.int(),
  points: z.number(),
})

export type GuessResult = z.infer<typeof guessResultSchema>
export type QuestionResult = z.infer<typeof questionResultSchema>
export type ExamResult = z.infer<typeof examResultSchema>
