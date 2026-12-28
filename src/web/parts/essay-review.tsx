import type { ReactElement } from 'react'
import type { EssayGrade, EssayQuestion } from '../../shared/exam-schema.ts'
import styles from './essay-review.module.css'

const format = (value: number): string => value.toLocaleString('es', { maximumFractionDigits: 2 })

export const EssayReview = ({
  question,
  answer,
  grade,
  points,
}: {
  readonly question: EssayQuestion
  readonly answer: string | undefined
  readonly grade: EssayGrade | undefined
  readonly points: number
}): ReactElement => (
  <div className={styles.essay}>
    <p>
      <strong>
        {format(points)} de {format(question.points)} puntos.
      </strong>{' '}
      {grade?.comment ?? (answer === undefined ? 'La dejaste en blanco.' : 'Sin corregir.')}
    </p>
    {answer === undefined ? null : <blockquote>{answer}</blockquote>}
    <ul>
      {question.keyPoints.map((keyPoint, index) => {
        const isCovered = grade?.coveredKeyPoints.includes(index) ?? false
        return (
          <li key={keyPoint} data-covered={isCovered}>
            <span>{isCovered ? 'Lo has puesto' : 'Te faltó'}</span>
            {keyPoint}
          </li>
        )
      })}
    </ul>
  </div>
)
