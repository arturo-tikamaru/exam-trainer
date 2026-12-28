import type { ReactElement } from 'react'
import type { TakingState } from '../../shared/study-state.ts'
import styles from './question-map.module.css'

export const QuestionMap = ({
  state: { exam, answers, position },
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
            aria-label={`Pregunta ${index + 1}, ${id in answers ? 'contestada' : 'en blanco'}`}
            data-answered={id in answers}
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
