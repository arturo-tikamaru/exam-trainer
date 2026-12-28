import type { ReactElement } from 'react'
import { isPending, type BackgroundTask } from '../../shared/task-schema.ts'
import { Button } from '../components/arc/button/button.tsx'
import type { StudyActions } from '../use-study.ts'
import styles from './task-list.module.css'

export const TaskActions = ({
  task,
  request,
}: {
  readonly task: BackgroundTask
  readonly request: StudyActions['request']
}): ReactElement => {
  const { id, job, status } = task
  const act = (action: 'discard' | 'open' | 'retry'): void => {
    void request('tasks', { id, action })
  }
  return (
    <div className={styles.actions}>
      {status === 'ready' ? (
        <Button
          size="sm"
          onClick={() => {
            act('open')
          }}
        >
          {job.kind === 'exam' ? 'Hacer examen' : 'Estudiar'}
        </Button>
      ) : null}
      {status === 'failed' ? (
        <Button
          size="sm"
          onClick={() => {
            act('retry')
          }}
        >
          Probar otra vez
        </Button>
      ) : null}
      <Button
        size="sm"
        variant="ghost"
        onClick={() => {
          act('discard')
        }}
      >
        {isPending(task) ? 'Cancelar' : 'Quitar'}
      </Button>
    </div>
  )
}
