import { useEffect, useRef, type ReactElement } from 'react'
import { Button } from '../components/arc/button/button.tsx'
import { TextShimmer } from '../components/arc/text-shimmer/text-shimmer.tsx'
import { TicketForm } from '../parts/ticket-form.tsx'
import { TicketMessage } from '../parts/ticket-message.tsx'
import { hidesAnswers, pauseNotice, returnLabel } from '../report-copy.ts'
import type { ScreenProps } from './screen-props.ts'
import styles from './ticket-screen.module.css'

export const TicketScreen = ({
  state: { name, paused, pausedAt, ticket },
  send,
}: ScreenProps<'checking-report' | 'writing-report'>): ReactElement => {
  const end = useRef<HTMLLIElement>(null)
  const messages = ticket?.messages ?? []
  useEffect(() => {
    end.current?.scrollIntoView({ block: 'nearest' })
  }, [messages.length])
  return (
    <main className={styles.page}>
      <header>
        <h1>{ticket === null ? '¿Qué error has visto?' : ticket.title}</h1>
        <p>{pauseNotice(paused, pausedAt)}</p>
      </header>
      <ol className={styles.messages} aria-live="polite">
        {messages.map((message, index) => (
          <TicketMessage
            key={`${index}-${message.text}`}
            message={message}
            hasSecrets={hidesAnswers(paused)}
          />
        ))}
        {name === 'checking-report' ? (
          <li>
            <TextShimmer>El agente lo está comprobando en tus apuntes</TextShimmer>
          </li>
        ) : null}
        <li ref={end} />
      </ol>
      <TicketForm
        paused={paused}
        ticketTarget={ticket?.targetId}
        isBusy={name === 'checking-report'}
        send={send}
      />
      <footer className={styles.actions}>
        {ticket === null ? null : (
          <Button
            variant="secondary"
            onClick={() => {
              send({ type: 'report-closed' })
            }}
          >
            Está resuelto, cerrar ticket
          </Button>
        )}
        <Button
          variant="ghost"
          onClick={() => {
            send({ type: 'report-left' })
          }}
        >
          {returnLabel(paused)}
        </Button>
      </footer>
    </main>
  )
}
