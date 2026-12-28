import type { ReactElement } from 'react'
import type { Source } from '../../shared/exam-schema.ts'
import styles from './source-quote.module.css'

export const SourceQuote = ({
  source: { document, section, quote },
}: {
  readonly source: Source
}): ReactElement => (
  <figure className={styles.source}>
    <blockquote>«{quote.replaceAll('**', '')}»</blockquote>
    <figcaption>
      {document}, {section}
    </figcaption>
  </figure>
)
