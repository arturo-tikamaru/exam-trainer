import { z } from 'zod'
import { examRequestSchema, subjectSchema } from './exam-schema.ts'

const jobSchema = z.discriminatedUnion('kind', [
  z.object({ kind: z.literal('exam'), request: examRequestSchema }),
  z.object({
    kind: z.literal('cards'),
    subject: subjectSchema,
    topics: z.array(z.string()).nullish(),
  }),
])

const failureReasonSchema = z.enum([
  'claude-missing',
  'notes-missing',
  'signed-out',
  'limit-reached',
  'timed-out',
  'offline',
  'invalid-draft',
  'unexpected',
])

export const taskSchema = z.object({
  id: z.string(),
  job: jobSchema,
  status: z.enum(['queued', 'working', 'ready', 'failed']),
  reason: failureReasonSchema.nullable(),
})

const maxPendingTasks = 4

export type FailureReason = z.infer<typeof failureReasonSchema>
export type BackgroundTask = z.infer<typeof taskSchema>

export const isPending = ({ status }: BackgroundTask): boolean =>
  status === 'queued' || status === 'working'

export const isQueueFull = (tasks: readonly BackgroundTask[]): boolean =>
  tasks.filter(isPending).length >= maxPendingTasks
