import type { ReactElement } from 'react'
import type { ExamResult, QuestionResult } from '../../shared/exam-result.ts'
import styles from './score-summary.module.css'

const passingScore = 5

const format = (value: number): string =>
  value.toLocaleString('es', { minimumFractionDigits: 1, maximumFractionDigits: 2 })

export const ScoreSummary = ({
  result,
  title,
}: {
  readonly result: ExamResult
  readonly title: string
}): ReactElement => {
  const count = (outcome: QuestionResult['outcome']): number =>
    result.questions.filter((question) => question.outcome === outcome).length
  const facts = [
    { name: 'Aciertos', value: String(count('correct')) },
    { name: 'Fallos', value: String(count('wrong')) },
    { name: 'En blanco', value: String(count('blank')) },
    { name: 'Perdido por fallos', value: format(result.lostToPenalty) },
  ]
  const hasChoices = count('correct') + count('wrong') > 0
  return (
    <header className={styles.summary}>
      <p>{title}</p>
      <h1>
        {format(result.outOfTen)}{' '}
        <small>{result.outOfTen >= passingScore ? 'Aprobado' : 'Suspenso'}</small>
      </h1>
      {hasChoices ? (
        <dl>
          {facts.map(({ name, value }) => (
            <div key={name}>
              <dt>{name}</dt>
              <dd>{value}</dd>
            </div>
          ))}
        </dl>
      ) : null}
    </header>
  )
}
