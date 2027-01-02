import type { ReactElement } from 'react'
import { essayOf, marksOf, type Answer } from 'contract/answer-schema.ts'
import type { QuestionResult } from 'contract/exam-result.ts'
import type { EssayGrade, Question, Subject } from 'contract/exam-schema.ts'
import { Badge } from '../components/arc/badge/badge.tsx'
import { Button } from '../components/arc/button/button.tsx'
import { EssayReview } from './essay-review.tsx'
import styles from './question-review.module.css'
import { SketchReview } from './sketch-review.tsx'
import { SourceQuote } from './source-quote.tsx'
import { StudyImage } from './study-image.tsx'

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
  result: { outcome, points, zones },
  grade,
  onAsk,
}: {
  readonly number: number
  readonly question: Question
  readonly subject: Subject
  readonly answer: Answer | undefined
  readonly isUnsure: boolean
  readonly result: QuestionResult
  readonly grade: EssayGrade | undefined
  readonly onAsk: () => void
}): ReactElement => (
  <li className={styles.item}>
    <h2>
      {number}. {question.prompt}
    </h2>
    {question.kind === 'essay' && question.sketch !== null && question.image !== null ? (
      <SketchReview
        photo={{ subject, image: question.image, sketch: question.sketch }}
        marks={marksOf(answer)}
        results={zones}
      />
    ) : (
      <StudyImage subject={subject} name={question.image} />
    )}
    <div className={styles.badges}>
      <Badge tone={outcomeBadges[outcome].tone}>{outcomeBadges[outcome].label}</Badge>
      {isUnsure ? <Badge tone="warning">Con dudas, repásala</Badge> : null}
    </div>
    {question.kind === 'essay' ? (
      <EssayReview
        question={question}
        answer={essayOf(answer)}
        isBlank={answer === undefined}
        grade={grade}
        points={points}
      />
    ) : (
      <>
        {outcome === 'wrong' ? <p>Tu respuesta: {question.options[Number(answer)]}</p> : null}
        <p>
          <strong>{question.options[question.correctIndex]}.</strong> {question.explanation}
        </p>
      </>
    )}
    <SourceQuote source={question.source} />
    <Button variant="secondary" size="sm" onClick={onAsk}>
      Preguntar sobre esta
    </Button>
  </li>
)
