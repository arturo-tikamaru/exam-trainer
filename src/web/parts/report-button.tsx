import type { ReactElement } from 'react'
import type { StateName, StudyState } from '../../shared/study-state.ts'
import { Button } from '../components/arc/button/button.tsx'
import type { StudyActions } from '../use-study.ts'
import styles from './report-button.module.css'

const statesWithContent = new Set<StateName>([
  'answering',
  'practicing',
  'reviewing',
  'studying-cards',
])

export const ReportButton = ({
  state,
  send,
}: {
  readonly state: StudyState
  readonly send: StudyActions['send']
}): ReactElement | null =>
  statesWithContent.has(state.name) ? (
    <div className={styles.corner}>
      <Button
        variant="secondary"
        size="sm"
        onClick={() => {
          send({ type: 'report-opened' })
        }}
      >
        Reportar un error
      </Button>
    </div>
  ) : null
