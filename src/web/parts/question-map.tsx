import type { ReactElement } from 'react'
import type { TakingState } from '../../shared/study-state.ts'
import styles from './question-map.module.css'

const describe = (isAnswered: boolean, isUnsure: boolean): string => {
  if (!isAnswered) return 'en blanco'
  return isUnsure ? 'contestada con dudas' : 'contestada'
}

export const QuestionMap = ({
  state: { exam, answers, position, unsure },
  onOpen,
}: {
  readonly state: TakingState
  readonly onOpen: (position: number) => void
}): ReactElement => (
  <nav aria-label="Preguntas">
    <ol className={styles.map}>
      {exam.questions.map(({ id }, index) => (
        <li key={id}>
          <button
            type="button"
            aria-current={index === position ? 'step' : undefined}
            aria-label={`Pregunta ${index + 1}, ${describe(id in answers, unsure.includes(id))}`}
            data-answered={id in answers}
            data-unsure={unsure.includes(id)}
            onClick={() => {
              onOpen(index)
            }}
          >
            {index + 1}
          </button>
        </li>
      ))}
    </ol>
  </nav>
)
