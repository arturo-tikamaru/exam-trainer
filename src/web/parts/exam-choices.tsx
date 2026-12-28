import type { ReactElement, ReactNode } from 'react'
import { examRequestSchema, subjectSchema, type ExamRequest } from '../../shared/exam-schema.ts'
import { subjectNames } from '../../shared/subject-names.ts'
import { RadioCards } from '../components/arc/radio-cards/radio-cards.tsx'
import { daysLabel, daysUntil, subjects } from '../subjects.ts'

const modes = [
  { value: 'mock', label: 'Simulacro', description: 'Con reloj y sin ayuda' },
  { value: 'practice', label: 'Con ayuda', description: 'Sin reloj y con un chat para tus dudas' },
]

const formats = [
  { value: 'short', label: 'Corto', questions: 'Unas pocas', time: '25 minutos' },
  { value: 'full', label: 'Completo', questions: 'Tantas como en el examen real', time: '2 horas' },
  {
    value: 'mistakes',
    label: 'Lo que fallo',
    questions: 'De temas que fallaste antes',
    time: '25 minutos',
  },
]

export const ExamChoices = ({
  request,
  hasMistakes,
  onChange,
  children,
}: {
  readonly request: ExamRequest
  readonly hasMistakes: boolean
  readonly onChange: (request: ExamRequest) => void
  readonly children: ReactNode
}): ReactElement => {
  const change = (patch: Record<string, string>): void => {
    onChange(examRequestSchema.parse({ ...request, ...patch }))
  }
  const now = new Date()
  return (
    <>
      <RadioCards
        aria-label="Asignatura"
        layout="list"
        options={subjectSchema.options.map((subject) => ({
          value: subject,
          label: subjectNames[subject],
          description: `${subjects[subject].examLabel}. ${subjects[subject].composition}`,
          meta: daysLabel(daysUntil(subjects[subject].examDate, now)),
        }))}
        value={request.subject}
        onValueChange={(subject) => {
          change({ subject, format: 'short' })
        }}
      />
      {children}
      <h2>¿Cómo quieres hacerlo?</h2>
      <RadioCards
        aria-label="Cómo hacerlo"
        options={modes}
        value={request.mode}
        onValueChange={(mode) => {
          change({ mode })
        }}
      />
      <h2>¿Qué preguntas?</h2>
      <RadioCards
        aria-label="Qué preguntas"
        options={formats.map(({ value, label, questions, time }) => ({
          value,
          label,
          description: request.mode === 'mock' ? `${questions}, en ${time}` : questions,
          disabled: value === 'mistakes' ? !hasMistakes : false,
          disabledReason: 'Cuando hayas hecho algún examen de esta asignatura',
        }))}
        value={request.format}
        onValueChange={(format) => {
          change({ format })
        }}
      />
    </>
  )
}
