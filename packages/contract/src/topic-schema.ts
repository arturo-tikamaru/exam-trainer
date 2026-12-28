import { z } from 'zod'
import { subjectSchema } from './exam-schema.ts'

export const topicOptionSchema = z.object({
  id: z.string(),
  title: z.string(),
  warning: z.string().nullable(),
})

export const topicChoiceSchema = z.object({
  subject: subjectSchema,
  options: z.array(topicOptionSchema),
  chosen: z.array(z.string()),
})

export type TopicChoice = z.infer<typeof topicChoiceSchema>
