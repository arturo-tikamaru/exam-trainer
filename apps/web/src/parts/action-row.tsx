import type { ReactElement, ReactNode } from 'react'
import styles from './action-row.module.css'

export const ActionRow = ({
  title,
  detail,
  children,
}: {
  readonly title: string
  readonly detail: string
  readonly children: ReactNode
}): ReactElement => (
  <li className={styles.row}>
    <div>
      <h2>{title}</h2>
      <p aria-live="polite">{detail}</p>
    </div>
    <div className={styles.actions}>{children}</div>
  </li>
)
