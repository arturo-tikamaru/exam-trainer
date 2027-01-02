import type { ReactElement, ReactNode } from 'react'
import { essayOf, type Answer } from 'contract/answer-schema.ts'
import type { QuestionResult } from 'contract/exam-result.ts'
import type { EssayGrade, Question, Subject } from 'contract/exam-schema.ts'
import { Badge } from '../components/arc/badge/badge.tsx'
import { Button } from '../components/arc/button/button.tsx'
import { EssayReview } from './essay-review.tsx'
import { PictureReview } from './picture-review.tsx'
import styles from './question-review.module.css'
import { SourceQuote } from './source-quote.tsx'

const outcomeBadges = {
  correct: { tone: 'success', label: 'Acierto' },
  wrong: { tone: 'danger', label: 'Fallo' },
  blank: { tone: 'neutral', label: 'En blanco' },
  graded: { tone: 'info', label: 'Desarrollo' },
} as const

export const QuestionReview = ({
  number,
  question,
  subject,
  answer,
  isUnsure,
  result,
  grade,
  onAsk,
  children,
}: {
  readonly number: number
  readonly question: Question
  readonly subject: Subject
  readonly answer: Answer | undefined
  readonly isUnsure: boolean
  readonly result: QuestionResult
  readonly grade: EssayGrade | undefined
  readonly onAsk: () => void
  readonly children: ReactNode
}): ReactElement => (
  <li className={styles.item}>
    <h2>
      {number}. {question.prompt}
    </h2>
    <PictureReview question={question} subject={subject} answer={answer} result={result} />
    <div className={styles.badges}>
      <Badge tone={outcomeBadges[result.outcome].tone}>{outcomeBadges[result.outcome].label}</Badge>
      {isUnsure ? <Badge tone="warning">Con dudas, repásala</Badge> : null}
    </div>
    {question.kind === 'essay' ? (
      <EssayReview
        question={question}
        answer={essayOf(answer)}
        isBlank={answer === undefined}
        grade={grade}
        points={result.points}
      />
    ) : (
      <>
        {result.outcome === 'wrong' ? (
          <p>Tu respuesta: {question.options[Number(answer)]}</p>
        ) : null}
        <p>
          <strong>{question.options[question.correctIndex]}.</strong> {question.explanation}
        </p>
      </>
    )}
    <SourceQuote source={question.source} />
    <Button variant="secondary" size="sm" onClick={onAsk}>
      Preguntar sobre esta
    </Button>
    {children}
  </li>
)
