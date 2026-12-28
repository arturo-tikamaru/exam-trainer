import type { ReactElement } from 'react'
import type { Doubt } from '../../shared/study-record.ts'
import { TextShimmer } from '../components/arc/text-shimmer/text-shimmer.tsx'
import styles from './doubt-message.module.css'
import { SourceQuote } from './source-quote.tsx'

export const DoubtMessage = ({
  number,
  text,
  reply,
}: {
  readonly number: number
  readonly text: string
  readonly reply: Doubt['reply'] | undefined
}): ReactElement => (
  <li className={styles.message}>
    <p className={styles.doubt}>
      <small>Pregunta {number}</small>
      {text}
    </p>
    {reply === undefined ? <TextShimmer>El agente está mirando tus apuntes</TextShimmer> : null}
    {reply?.paragraphs.map((paragraph) => (
      <p key={paragraph}>{paragraph}</p>
    ))}
    {reply?.sources.map((source) => (
      <SourceQuote key={source.quote} source={source} />
    ))}
    {reply?.web.map(({ statement, url, quote, section }) => (
      <section key={quote} className={styles.finding}>
        <p>{statement}</p>
        <blockquote>«{quote}»</blockquote>
        <a href={url} target="_blank" rel="noreferrer">
          Leído en {new URL(url).hostname}
          {section === null ? '' : `, «${section}»`}
        </a>
      </section>
    ))}
  </li>
)
