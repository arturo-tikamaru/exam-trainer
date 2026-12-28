import type { ReactElement } from 'react'
import { subjectNames } from '../../shared/subject-names.ts'
import { isQueueFull } from '../../shared/task-schema.ts'
import { Button } from '../components/arc/button/button.tsx'
import { SectionNav } from '../parts/section-nav.tsx'
import { TaskList } from '../parts/task-list.tsx'
import { TopicPicker } from '../parts/topic-picker.tsx'
import styles from './choosing-cards-screen.module.css'
import { hasNoTopics } from '../topic-copy.ts'
import type { ScreenProps } from './screen-props.ts'

const deckStatus = (total: number, due: number): string => {
  if (total === 0) return 'Aún no tienes tarjetas'
  if (due === 0) return `${total} tarjetas. Hoy no te toca repasar ninguna`
  return `${total} tarjetas, ${due} para repasar hoy`
}

export const ChoosingCardsScreen = ({
  view,
  send,
  request,
}: ScreenProps<'choosing-cards'>): ReactElement => (
  <>
    <SectionNav current="cards" send={send} />
    <main className={styles.page}>
      <h1>Tarjetas para memorizar</h1>
      <p>
        Lee la pregunta, contesta de memoria y mira la respuesta. Las que falles vuelven a salir.
      </p>
      <ul>
        {view.decks.map(({ subject, total, due }) => (
          <li key={subject}>
            <div>
              <h2>{subjectNames[subject]}</h2>
              <p>{deckStatus(total, due)}</p>
            </div>
            <div className={styles.actions}>
              <Button
                variant={due === 0 ? 'primary' : 'secondary'}
                disabled={isQueueFull(view.tasks) || hasNoTopics(view.topics, subject)}
                onClick={() => {
                  send({ type: 'cards-requested', subject })
                }}
              >
                Crear 15
              </Button>
              {due > 0 ? (
                <Button
                  onClick={() => {
                    void request('decks', { subject })
                  }}
                >
                  Repasar
                </Button>
              ) : null}
            </div>
            {view.topics
              .filter((choice) => choice.subject === subject)
              .map((choice) => (
                <TopicPicker key={choice.subject} choice={choice} send={send} />
              ))}
          </li>
        ))}
      </ul>
      <TaskList tasks={view.tasks} topics={view.topics} request={request} />
    </main>
  </>
)
