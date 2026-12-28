import { useEffect, useRef, useState, type ReactElement } from 'react'
import type { Question } from '../../shared/exam-schema.ts'
import type { Doubt } from '../../shared/study-record.ts'
import { Button } from '../components/arc/button/button.tsx'
import type { StudyActions } from '../use-study.ts'
import { ChatForm } from './chat-form.tsx'
import styles from './doubt-chat.module.css'
import { DoubtMessage } from './doubt-message.tsx'

const quickDoubts = ['No la entiendo', '¿De dónde sale?'] as const

export const DoubtChat = ({
  question,
  number,
  doubts,
  request,
}: {
  readonly question: Question
  readonly number: number
  readonly doubts: readonly Doubt[]
  readonly request: StudyActions['request']
}): ReactElement => {
  const [asked, setAsked] = useState<Pick<Doubt, 'number' | 'text'>>()
  const [hasFailed, setHasFailed] = useState(false)
  const list = useRef<HTMLOListElement>(null)
  const ask = (text: string): void => {
    setAsked({ number, text })
    setHasFailed(false)
    request('doubts', { number, text })
      .catch(() => {
        setHasFailed(true)
      })
      .finally(() => {
        setAsked(undefined)
      })
  }

  useEffect(() => {
    list.current?.scrollTo({ top: list.current.scrollHeight })
  }, [doubts, asked])

  return (
    <aside className={styles.chat} aria-label="Dudas">
      <h2>Dudas</h2>
      <ol ref={list} aria-live="polite">
        {doubts.map((doubt, index) => (
          <DoubtMessage key={`${doubt.number}-${index}`} {...doubt} />
        ))}
        {asked === undefined ? null : <DoubtMessage {...asked} reply={undefined} />}
        {hasFailed ? <li>No se ha enviado. Vuelve a intentarlo.</li> : null}
      </ol>
      <section className={styles.about}>
        <h3>Sobre la pregunta {number}</h3>
        <p>{question.prompt}</p>
        <div>
          {quickDoubts.map((text) => (
            <Button
              key={text}
              variant="secondary"
              size="sm"
              disabled={asked !== undefined}
              onClick={() => {
                ask(text)
              }}
            >
              {text}
            </Button>
          ))}
        </div>
        <ChatForm isBusy={asked !== undefined} onAsk={ask} />
      </section>
    </aside>
  )
}
