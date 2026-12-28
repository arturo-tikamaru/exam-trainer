import type { ReactElement } from 'react'
import SegmentedControl from '../components/arc/segmented-control/segmented-control.tsx'
import type { StudyActions } from '../use-study.ts'
import styles from './section-nav.module.css'

const sections = [
  { value: 'exams', label: 'Exámenes' },
  { value: 'cards', label: 'Tarjetas' },
  { value: 'more', label: 'Más' },
]

const events = {
  exams: 'exams-visited',
  cards: 'cards-visited',
  more: 'tickets-visited',
} as const

const isSection = (value: string): value is keyof typeof events => value in events

export const SectionNav = ({
  current,
  send,
}: {
  readonly current: keyof typeof events
  readonly send: StudyActions['send']
}): ReactElement => (
  <nav className={styles.nav}>
    <SegmentedControl
      label="Sección"
      options={sections}
      value={current}
      onValueChange={(value) => {
        if (isSection(value)) send({ type: events[value] })
      }}
    />
  </nav>
)
