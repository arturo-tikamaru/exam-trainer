import { z } from 'zod'
import { strokeSchema } from './sketch-schema.ts'

const marksSchema = z.record(z.string(), strokeSchema)

const answerSchema = z.union([
  z.number(),
  z.string(),
  z.object({ essay: z.string(), marks: marksSchema }),
])

export const answersSchema = z.record(z.string(), answerSchema)

export type Marks = Readonly<z.infer<typeof marksSchema>>
export type Answer = z.infer<typeof answerSchema>

export const essayOf = (answer: Answer | undefined): string => {
  if (typeof answer === 'object') return answer.essay
  return typeof answer === 'string' ? answer : ''
}

export const marksOf = (answer: Answer | undefined): Marks =>
  typeof answer === 'object' ? answer.marks : {}
