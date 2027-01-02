import { useState, type ReactElement } from 'react'
import { Button } from '../components/arc/button/button.tsx'
import { DoubtChat } from '../parts/doubt-chat.tsx'
import { GuessAdvice } from '../parts/guess-advice.tsx'
import { OpinionForm } from '../parts/opinion-form.tsx'
import { QuestionReview } from '../parts/question-review.tsx'
import { ScoreSummary } from '../parts/score-summary.tsx'
import styles from './reviewing-screen.module.css'
import type { ScreenProps } from './screen-props.ts'

export const ReviewingScreen = ({
  state: { exam, answers, grades, result, unsure, guesses },
  view,
  send,
  request,
}: ScreenProps<'reviewing'>): ReactElement => {
  const [asked, setAsked] = useState(0)
  const question = exam.questions.at(asked)
  if (question === undefined) throw new Error(`No question at position ${asked}`)
  return (
    <div className={styles.page}>
      <main className={styles.results}>
        <ScoreSummary result={result} title={exam.title} />
        {guesses === null ? null : <GuessAdvice guesses={guesses} />}
        <ol className={styles.questions}>
          {result.questions.map((questionResult, index) => {
            const reviewed = exam.questions.at(index)
            return reviewed === undefined ? null : (
              <QuestionReview
                key={reviewed.id}
                number={index + 1}
                question={reviewed}
                subject={exam.subject}
                answer={answers[reviewed.id]}
                isUnsure={unsure.includes(reviewed.id)}
                result={questionResult}
                grade={grades.find(({ questionId }) => questionId === reviewed.id)}
                onAsk={() => {
                  setAsked(index)
                }}
              >
                <OpinionForm
                  questionId={reviewed.id}
                  saved={view.opinions.find(({ questionId }) => questionId === reviewed.id)}
                  send={send}
                />
              </QuestionReview>
            )
          })}
        </ol>
        <Button
          size="lg"
          onClick={() => {
            send({ type: 'closed' })
          }}
        >
          Hacer otro examen
        </Button>
      </main>
      <DoubtChat question={question} number={asked + 1} doubts={view.doubts} request={request} />
    </div>
  )
}
