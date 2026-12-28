import type { ReactElement } from 'react'
import type { RecordSummary } from '../../shared/study-record.ts'
import { subjectNames } from '../../shared/subject-names.ts'
import styles from './past-exams.module.css'

const modeNames = { mock: 'simulacro', practice: 'con ayuda' } as const
const dateFormat = new Intl.DateTimeFormat('es', { weekday: 'long', day: 'numeric' })

export const PastExams = ({
  records,
  onOpen,
}: {
  readonly records: readonly RecordSummary[]
  readonly onOpen: (id: string) => void
}): ReactElement => (
  <section className={styles.panel}>
    <h2>Tus exámenes</h2>
    {records.length === 0 ? <p>Aquí saldrán los que hagas, con su nota y tus dudas.</p> : null}
    <ul>
      {records.map(({ id, subject, finishedAt, mode, outOfTen }) => (
        <li key={id}>
          <button
            type="button"
            onClick={() => {
              onOpen(id)
            }}
          >
            <span>
              <strong>{subjectNames[subject]}</strong>
              <small>
                {dateFormat.format(finishedAt)}, {modeNames[mode]}
              </small>
            </span>
            <b>{outOfTen.toLocaleString('es', { maximumFractionDigits: 1 })}</b>
          </button>
        </li>
      ))}
    </ul>
  </section>
)
