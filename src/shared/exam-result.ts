import { z } from 'zod'

const questionResultSchema = z.object({
  questionId: z.string(),
  outcome: z.enum(['correct', 'wrong', 'blank', 'graded']),
  points: z.number(),
})

export const examResultSchema = z.object({
  questions: z.array(questionResultSchema),
  lostToPenalty: z.number(),
  outOfTen: z.number(),
})

export type QuestionResult = z.infer<typeof questionResultSchema>
export type ExamResult = z.infer<typeof examResultSchema>
