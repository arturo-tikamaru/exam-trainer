import { z } from 'zod'
import { subjectSchema } from './exam-schema.ts'

const opinionSchema = z.enum(['easy', 'hard', 'out-of-scope', 'badly-put'])

export const questionOpinionSchema = z.object({
  questionId: z.string(),
  subject: subjectSchema,
  prompt: z.string(),
  opinion: opinionSchema,
  text: z.string(),
})

export type Opinion = z.infer<typeof opinionSchema>
export type QuestionOpinion = z.infer<typeof questionOpinionSchema>

export const opinionNames: Readonly<Record<Opinion, string>> = {
  easy: 'Muy fácil',
  hard: 'Muy difícil',
  'out-of-scope': 'No entra',
  'badly-put': 'Mal planteada',
}

export const { options: opinions } = opinionSchema
