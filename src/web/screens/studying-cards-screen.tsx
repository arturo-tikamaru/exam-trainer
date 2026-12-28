import type { ReactElement } from 'react'
import { subjectNames } from '../../shared/subject-names.ts'
import { Button } from '../components/arc/button/button.tsx'
import { SourceQuote } from '../parts/source-quote.tsx'
import { StudyImage } from '../parts/study-image.tsx'
import type { ScreenProps } from './screen-props.ts'
import styles from './studying-cards-screen.module.css'

export const StudyingCardsScreen = ({
  state: { subject, queue, isRevealed, learned },
  send,
}: ScreenProps<'studying-cards'>): ReactElement | null => {
  const [card] = queue
  if (card === undefined) return null
  const grade = (isKnown: boolean): void => {
    send({ type: 'card-graded', isKnown })
  }
  return (
    <main className={styles.page}>
      <header>
        <p>
          {subjectNames[subject]}. {learned} sabidas, {queue.length} por repasar
        </p>
        <Button
          variant="ghost"
          size="sm"
          onClick={() => {
            send({ type: 'closed' })
          }}
        >
          Terminar
        </Button>
      </header>
      <article aria-live="polite">
        <h1>{card.front}</h1>
        <StudyImage subject={subject} name={card.image} />
        {isRevealed ? (
          <>
            <p>{card.back}</p>
            <SourceQuote source={card.source} />
          </>
        ) : null}
      </article>
      <footer>
        {isRevealed ? (
          <>
            <Button
              size="lg"
              variant="secondary"
              onClick={() => {
                grade(false)
              }}
            >
              No la sabía
            </Button>
            <Button
              size="lg"
              onClick={() => {
                grade(true)
              }}
            >
              La sabía
            </Button>
          </>
        ) : (
          <Button
            size="lg"
            onClick={() => {
              send({ type: 'card-revealed' })
            }}
          >
            Ver respuesta
          </Button>
        )}
      </footer>
    </main>
  )
}
