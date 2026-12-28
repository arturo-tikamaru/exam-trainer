import type { ReactElement } from 'react'
import { Button } from '../components/arc/button/button.tsx'
import styles from './centered-screen.module.css'
import type { ScreenProps } from './screen-props.ts'

export const ReadyScreen = ({
  state: { request, exam },
  send,
}: ScreenProps<'ready'>): ReactElement => {
  const { length: essays } = exam.questions.filter(({ kind }) => kind === 'essay')
  const isPractice = request.mode === 'practice'
  return (
    <main className={styles.page}>
      <h1>{exam.title}</h1>
      <p>
        <strong>{exam.questions.length - essays}</strong> de test y <strong>{essays}</strong> de
        desarrollo.
        {exam.wrongAnswerPenalty > 0 ? ' Cada fallo resta 0,33. En blanco no resta.' : null}
      </p>
      <p>
        {isPractice
          ? 'Con ayuda: sin reloj y con un chat al lado para preguntar lo que no entiendas.'
          : `Simulacro: tienes ${exam.minutes} minutos y no puedes preguntar hasta entregar.`}
      </p>
      <div className={styles.actions}>
        <Button
          size="lg"
          onClick={() => {
            send({ type: 'exam-started' })
          }}
        >
          {isPractice ? 'Empezar con ayuda' : 'Empezar simulacro'}
        </Button>
        <Button
          size="lg"
          variant="ghost"
          onClick={() => {
            send({ type: 'closed' })
          }}
        >
          Ahora no
        </Button>
      </div>
    </main>
  )
}
