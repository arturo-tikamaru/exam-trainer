import { z } from 'zod'
import { diagramSchema } from './diagram-schema.ts'
import { sketchSchema } from './sketch-schema.ts'

const optionsPerQuestion = 4

export const subjectSchema = z.enum([
  'coastal-planning',
  'physical-oceanography',
  'cetacean-biology',
])

export const sourceSchema = z.object({
  document: z.string().min(1),
  section: z.string().min(1),
  quote: z.string().min(1),
})

const choiceQuestionSchema = z.object({
  kind: z.literal('choice'),
  id: z.string().min(1),
  prompt: z.string().min(1),
  options: z.array(z.string().min(1)).length(optionsPerQuestion),
  correctIndex: z
    .int()
    .min(0)
    .max(optionsPerQuestion - 1),
  explanation: z.string().min(1),
  source: sourceSchema,
  image: z.string().nullable(),
})

const essayQuestionSchema = z.object({
  kind: z.literal('essay'),
  id: z.string().min(1),
  prompt: z.string().min(1),
  points: z.number().positive(),
  keyPoints: z.array(z.string().min(1)).min(1),
  source: sourceSchema,
  image: z.string().nullable(),
  sketch: sketchSchema.nullish().transform((sketch) => sketch ?? null),
  diagram: diagramSchema.nullish().transform((diagram) => diagram ?? null),
})

const questionSchema = z.discriminatedUnion('kind', [choiceQuestionSchema, essayQuestionSchema])

export const examSchema = z
  .object({
    subject: subjectSchema,
    title: z.string().min(1),
    minutes: z.int().positive(),
    wrongAnswerPenalty: z.number().min(0).max(1),
    choicePoints: z.number().min(0),
    questions: z.array(questionSchema).min(1),
  })
  .refine(({ questions }) => new Set(questions.map(({ id }) => id)).size === questions.length, {
    error: 'Question ids must be unique',
  })

export const examRequestSchema = z.object({
  subject: subjectSchema,
  format: z.enum(['full', 'short', 'mistakes']),
  mode: z.enum(['mock', 'practice']),
  topics: z.array(z.string()).nullish(),
})

export const essayGradeSchema = z.object({
  questionId: z.string().min(1),
  coveredKeyPoints: z.array(z.int().min(0)),
  comment: z.string().min(1),
})

export type Source = z.infer<typeof sourceSchema>
export type Subject = z.infer<typeof subjectSchema>
export type EssayQuestion = z.infer<typeof essayQuestionSchema>
export type Question = z.infer<typeof questionSchema>
export type ExamRequest = z.infer<typeof examRequestSchema>
export type EssayGrade = z.infer<typeof essayGradeSchema>
