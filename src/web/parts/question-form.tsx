import type { ReactElement } from 'react'
import type { Question } from '../../shared/exam-schema.ts'
import { RadioCards } from '../components/arc/radio-cards/radio-cards.tsx'
import type { StudyActions } from '../use-study.ts'
import { EssayForm } from './essay-form.tsx'

export const QuestionForm = ({
  question,
  answer,
  send,
}: {
  readonly question: Question
  readonly answer: number | string | undefined
  readonly send: StudyActions['send']
}): ReactElement => {
  const { id: questionId } = question
  if (question.kind === 'choice')
    return (
      <RadioCards
        aria-label="Respuestas"
        layout="list"
        options={question.options.map((label, index) => ({ value: String(index), label }))}
        value={answer === undefined ? null : String(answer)}
        onValueChange={(value) => {
          send({ type: 'answer-given', questionId, answer: Number(value) })
        }}
      />
    )
  return (
    <EssayForm
      question={question}
      answer={String(answer ?? '')}
      onChange={(text) => {
        send(
          text.trim() === ''
            ? { type: 'answer-cleared', questionId }
            : { type: 'answer-given', questionId, answer: text },
        )
      }}
    />
  )
}
