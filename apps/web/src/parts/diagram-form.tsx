import type { ReactElement } from 'react'
import type { Labels } from 'contract/answer-schema.ts'
import { DiagramPicture, type Picture } from './diagram-picture.tsx'
import styles from './diagram-picture.module.css'

const maxLetters = 80

export const DiagramForm = ({
  picture,
  labels,
  onChange,
}: {
  readonly picture: Picture
  readonly labels: Labels
  readonly onChange: (labels: Labels) => void
}): ReactElement => (
  <DiagramPicture
    picture={picture}
    renderBox={(id, number) => (
      <input
        className={styles.field}
        aria-label={`Casilla ${number}`}
        placeholder={`${number}`}
        maxLength={maxLetters}
        autoComplete="off"
        spellCheck={false}
        value={labels[id] ?? ''}
        onChange={({ target: { value } }) => {
          const { [id]: _previous, ...others } = labels
          onChange(value.trim() === '' ? others : { ...others, [id]: value })
        }}
      />
    )}
  />
)
