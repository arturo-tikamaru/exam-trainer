import type { ReactElement } from 'react'
import type { Today } from '../../shared/study-record.ts'
import { shortNames } from '../../shared/subject-names.ts'
import { Button } from '../components/arc/button/button.tsx'
import type { StudyActions } from '../use-study.ts'
import styles from './today-list.module.css'

const Row = (props: {
  readonly title: string
  readonly detail: string
  readonly action: string
  readonly onStart: () => void
}): ReactElement => (
  <li>
    <div>
      <strong>{props.title}</strong>
      <small>{props.detail}</small>
    </div>
    <Button size="sm" variant="secondary" onClick={props.onStart}>
      {props.action}
    </Button>
  </li>
)

const countCards = (count: number): string => (count === 1 ? '1 tarjeta' : `${count} tarjetas`)

export const TodayList = ({
  today: { exam, decks },
  isBusy,
  send,
  request,
}: StudyActions & {
  readonly today: Today
  readonly isBusy: boolean
}): ReactElement => (
  <section className={styles.today}>
    <h2>Hoy toca</h2>
    {exam === null && decks.length === 0 ? (
      <p>{isBusy ? 'Hacer el examen que tienes en preparación.' : 'Nada más. Ya has terminado.'}</p>
    ) : null}
    <ul>
      {decks.map(({ subject, due }) => (
        <Row
          key={subject}
          title={`${countCards(due)} de ${shortNames[subject]}`}
          detail="Para repasar hoy"
          action="Repasar"
          onStart={() => {
            void request('decks', { subject })
          }}
        />
      ))}
      {exam === null ? null : (
        <Row
          title={`Examen corto de ${shortNames[exam.subject]}`}
          detail={
            exam.topic === null
              ? 'De lo que llevas estudiado'
              : `Tema ${exam.topic.id}, el que más fallas`
          }
          action="Crear"
          onStart={() => {
            const topics = exam.topic === null ? null : [exam.topic.id]
            const { subject } = exam
            send({
              type: 'exam-requested',
              request: { subject, format: 'short', mode: 'mock', topics },
            })
          }}
        />
      )}
    </ul>
  </section>
)
