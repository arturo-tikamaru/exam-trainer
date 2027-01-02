import { useState, type ReactElement, type ReactNode } from 'react'
import type { TakingState } from 'contract/study-state.ts'
import { Button } from '../components/arc/button/button.tsx'
import type { StudyActions } from '../use-study.ts'
import { QuestionForm } from './question-form.tsx'
import { QuestionMap } from './question-map.tsx'
import styles from './question-panel.module.css'
import { StudyImage } from './study-image.tsx'
import { SubmitBar } from './submit-bar.tsx'

export const QuestionPanel = ({
  state,
  send,
  status,
}: {
  readonly state: TakingState
  readonly send: StudyActions['send']
  readonly status: ReactNode
}): ReactElement => {
  const { exam, answers, position, unsure } = state
  const [isSubmitting, setIsSubmitting] = useState(false)
  const question = exam.questions.at(position)
  const open = (next: number): void => {
    setIsSubmitting(false)
    send({ type: 'question-opened', position: next })
  }
  if (question === undefined) throw new Error(`No question at position ${position}`)
  const isMarkable = question.kind === 'essay' && (question.sketch ?? question.diagram) !== null
  const isLast = position === exam.questions.length - 1

  return (
    <main className={styles.panel} data-wide={isMarkable}>
      <header className={styles.top}>
        <QuestionMap state={state} onOpen={open} />
        {status}
      </header>
      <section className={styles.question} key={question.id}>
        <h1>{question.prompt}</h1>
        <StudyImage subject={exam.subject} name={isMarkable ? null : question.image} />
        <QuestionForm
          question={question}
          subject={exam.subject}
          answer={answers[question.id]}
          send={send}
        />
        {question.kind === 'choice' && question.id in answers ? (
          <Button
            variant="ghost"
            size="sm"
            onClick={() => {
              send({ type: 'answer-cleared', questionId: question.id })
            }}
          >
            Dejar en blanco
          </Button>
        ) : null}
      </section>
      <SubmitBar
        blankCount={exam.questions.length - Object.keys(answers).length}
        isConfirming={isSubmitting}
        isFirst={position === 0}
        onBack={() => {
          open(position - 1)
        }}
        canDoubt={question.kind === 'choice'}
        isAnswered={question.id in answers}
        unsureCount={unsure.length}
        onNext={(isUnsure) => {
          if (question.kind === 'choice' && question.id in answers)
            send({ type: 'answer-rated', questionId: question.id, isUnsure })
          if (isLast) setIsSubmitting(true)
          else open(position + 1)
        }}
        onSubmit={() => {
          send({ type: 'exam-submitted' })
        }}
        nextLabel={isLast ? 'Entregar' : 'Siguiente'}
      />
    </main>
  )
}
