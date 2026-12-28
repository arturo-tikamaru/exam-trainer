import type { ReactElement } from 'react'
import type { TopicChoice } from '../../shared/topic-schema.ts'
import { Button } from '../components/arc/button/button.tsx'
import styles from './topic-picker.module.css'

export const TopicList = ({
  options,
  chosen,
  onChange,
}: {
  readonly options: TopicChoice['options']
  readonly chosen: readonly string[]
  readonly onChange: (topics: string[]) => void
}): ReactElement => {
  const hasAll = chosen.length === options.length
  return (
    <div>
      <Button
        size="sm"
        className={styles.all}
        variant="ghost"
        onClick={() => {
          onChange(hasAll ? [] : options.map(({ id }) => id))
        }}
      >
        {hasAll ? 'Quitar todos' : 'Marcar todos'}
      </Button>
      <div className={styles.topics} role="group" aria-label="Temas que entran">
        {options.map(({ id, title }) => (
          <label key={id}>
            <input
              type="checkbox"
              checked={chosen.includes(id)}
              onChange={({ target: { checked } }) => {
                onChange(checked ? [...chosen, id] : chosen.filter((other) => other !== id))
              }}
            />
            <span>{id}</span>
            {title}
          </label>
        ))}
      </div>
    </div>
  )
}
