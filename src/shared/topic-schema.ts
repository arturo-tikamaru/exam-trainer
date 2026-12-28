import { z } from 'zod'
import { subjectSchema } from './exam-schema.ts'

export const topicChoiceSchema = z.object({
  subject: subjectSchema,
  options: z.array(z.object({ id: z.string(), title: z.string(), warning: z.string().nullable() })),
  chosen: z.array(z.string()),
})

export type TopicChoice = z.infer<typeof topicChoiceSchema>
