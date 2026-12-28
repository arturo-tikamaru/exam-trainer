import type { ReactElement } from 'react'
import type { Content, TicketMessage as Message } from '../../shared/ticket-schema.ts'
import styles from './doubt-message.module.css'
import { SourceQuote } from './source-quote.tsx'
import changes from './ticket-message.module.css'

const Version = ({
  title,
  content: { prompt, answers },
}: {
  readonly title: string
  readonly content: Content
}): ReactElement => (
  <section>
    <h3>{title}</h3>
    <p>{prompt}</p>
    <ul>
      {answers.map((answer) => (
        <li key={answer}>{answer}</li>
      ))}
    </ul>
  </section>
)

export const TicketMessage = ({
  message: { isFromStudent, text, evidence, change },
  hasSecrets,
}: {
  readonly message: Message
  readonly hasSecrets: boolean
}): ReactElement => (
  <li className={styles.message}>
    <p className={isFromStudent ? styles.doubt : undefined}>{text}</p>
    {hasSecrets && (evidence !== null || change !== null) ? (
      <p className={changes.hidden}>
        Cuando veas la respuesta podrás abrir este ticket y comprobar de dónde sale.
      </p>
    ) : null}
    {hasSecrets || change === null ? null : (
      <div className={changes.versions}>
        <Version title="Antes" content={change.before} />
        <Version title="Ahora" content={change.after} />
      </div>
    )}
    {hasSecrets || evidence === null ? null : <SourceQuote source={evidence} />}
  </li>
)
