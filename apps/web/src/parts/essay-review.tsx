import type { ReactElement } from 'react'
import type { EssayGrade, EssayQuestion } from 'contract/exam-schema.ts'
import styles from './essay-review.module.css'

const format = (value: number): string => value.toLocaleString('es', { maximumFractionDigits: 2 })

const missingComment = (answer: string, isBlank: boolean): string => {
  if (isBlank) return 'La dejaste en blanco.'
  return answer.trim() === '' ? 'No escribiste la explicación.' : 'Sin corregir.'
}

export const EssayReview = ({
  question,
  answer,
  isBlank,
  grade,
  points,
}: {
  readonly question: EssayQuestion
  readonly answer: string
  readonly isBlank: boolean
  readonly grade: EssayGrade | undefined
  readonly points: number
}): ReactElement => (
  <div className={styles.essay}>
    <p>
      <strong>
        {format(points)} de {format(question.points)} puntos.
      </strong>{' '}
      {grade?.comment ?? missingComment(answer, isBlank)}
    </p>
    {answer === '' ? null : <blockquote>{answer}</blockquote>}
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
