import { useState, type ReactElement } from 'react'
import type { TopicChoice } from '../../shared/topic-schema.ts'
import { Button } from '../components/arc/button/button.tsx'
import { describeTopics } from '../topic-copy.ts'
import type { StudyActions } from '../use-study.ts'
import { TopicList } from './topic-list.tsx'
import styles from './topic-picker.module.css'

const explain = (total: number, chosen: number): string => {
  if (chosen === 0) return 'Elige al menos uno'
  return chosen === total ? 'Entra toda la asignatura' : 'Solo entra lo que llevas estudiado'
}

export const TopicPicker = ({
  choice: { subject, options, chosen: saved },
  send,
}: {
  readonly choice: TopicChoice
  readonly send: StudyActions['send']
}): ReactElement | null => {
  const [isOpen, setIsOpen] = useState(false)
  const [chosen, setChosen] = useState(saved)
  const warnings = options.flatMap(({ id, warning }) =>
    warning === null || chosen.includes(id) ? [] : [warning],
  )
  if (options.length === 0) return null
  return (
    <div className={styles.picker}>
      <div className={styles.summary}>
        <div>
          <strong>{describeTopics(options, chosen)}</strong>
          <p>{explain(options.length, chosen.length)}</p>
        </div>
        <Button
          size="sm"
          variant="secondary"
          aria-expanded={isOpen}
          onClick={() => {
            setIsOpen(!isOpen)
          }}
        >
          {isOpen ? 'Listo' : 'Elegir temas'}
        </Button>
      </div>
      {chosen.length === 0 ? null : warnings.map((warning) => <p key={warning}>{warning}</p>)}
      {isOpen ? (
        <TopicList
          options={options}
          chosen={chosen}
          onChange={(topics) => {
            setChosen(topics)
            send({ type: 'topics-chosen', subject, topics })
          }}
        />
      ) : null}
    </div>
  )
}
