import { useState, type ReactElement } from 'react'
import {
  opinionNames,
  opinions,
  type Opinion,
  type QuestionOpinion,
} from 'contract/opinion-schema.ts'
import { Button } from '../components/arc/button/button.tsx'
import { Textarea } from '../components/arc/textarea/textarea.tsx'
import type { StudyActions } from '../use-study.ts'
import styles from './opinion-form.module.css'

const maxLetters = 300

export const OpinionForm = ({
  questionId,
  saved,
  send,
}: {
  readonly questionId: string
  readonly saved: QuestionOpinion | undefined
  readonly send: StudyActions['send']
}): ReactElement => {
  const [chosen, setChosen] = useState<Opinion | null>(saved?.opinion ?? null)
  const [text, setText] = useState(saved?.text ?? '')
  const isBadlyPut = chosen === 'badly-put'
  const isMissingText = isBadlyPut && text.trim() === ''
  const judge = (opinion: Opinion | null, note: string): void => {
    setChosen(opinion)
    setText(note)
    send({ type: 'question-judged', questionId, opinion, text: note })
  }
  return (
    <section className={styles.opinion} aria-label="Tu opinión sobre la pregunta">
      <h3>¿Qué te ha parecido esta pregunta?</h3>
      <div>
        {opinions.map((opinion) => (
          <Button
            key={opinion}
            variant="secondary"
            size="sm"
            aria-pressed={opinion === chosen}
            onClick={() => {
              if (opinion === chosen) judge(null, '')
              else judge(opinion, text)
            }}
          >
            {opinionNames[opinion]}
          </Button>
        ))}
      </div>
      {chosen === null ? null : (
        <Textarea
          label={isBadlyPut ? '¿Qué le pasa?' : 'Si quieres, explica por qué'}
          description={
            isMissingText
              ? 'Hace falta que lo expliques para guardarla.'
              : 'Guardada. Se tendrá en cuenta en los próximos exámenes.'
          }
          rows={2}
          maxLength={maxLetters}
          required={isBadlyPut}
          value={text}
          onChange={({ target: { value } }) => {
            judge(chosen, value)
          }}
        />
      )}
    </section>
  )
}
