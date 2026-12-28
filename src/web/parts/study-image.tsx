import { useState, type ReactElement } from 'react'
import type { Subject } from '../../shared/exam-schema.ts'
import styles from './study-image.module.css'

export const StudyImage = ({
  subject,
  name,
}: {
  readonly subject: Subject
  readonly name: string | null
}): ReactElement | null => {
  const [isLarge, setIsLarge] = useState(false)
  if (name === null) return null
  return (
    <button
      type="button"
      className={isLarge ? styles.large : styles.image}
      aria-label={isLarge ? 'Reducir la imagen' : 'Ampliar la imagen'}
      onClick={() => {
        setIsLarge(!isLarge)
      }}
    >
      <img src={`/api/images/${subject}/${name}`} alt="Imagen de la pregunta" />
    </button>
  )
}
