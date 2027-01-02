import type { ReactElement } from 'react'
import type { Answer } from 'contract/answer-schema.ts'
import type { Question, Subject } from 'contract/exam-schema.ts'
import { RadioCards } from '../components/arc/radio-cards/radio-cards.tsx'
import type { StudyActions } from '../use-study.ts'
import { EssayForm } from './essay-form.tsx'

export const QuestionForm = ({
  question,
  subject,
  answer,
  send,
}: {
  readonly question: Question
  readonly subject: Subject
  readonly answer: Answer | undefined
  readonly send: StudyActions['send']
}): ReactElement => {
  const { id: questionId } = question
  if (question.kind === 'choice')
    return (
      <RadioCards
        aria-label="Respuestas"
        layout="list"
        options={question.options.map((label, index) => ({ value: String(index), label }))}
        value={typeof answer === 'number' ? String(answer) : null}
        onValueChange={(value) => {
          send({ type: 'answer-given', questionId, answer: Number(value) })
        }}
      />
    )
  return (
    <EssayForm
      question={question}
      subject={subject}
      answer={answer}
      onChange={(next) => {
        send(
          next === undefined
            ? { type: 'answer-cleared', questionId }
            : { type: 'answer-given', questionId, answer: next },
        )
      }}
    />
  )
}
