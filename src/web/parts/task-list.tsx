import type { ReactElement } from 'react'
import { subjectNames } from '../../shared/subject-names.ts'
import type { BackgroundTask } from '../../shared/task-schema.ts'
import type { TopicChoice } from '../../shared/topic-schema.ts'
import { TextShimmer } from '../components/arc/text-shimmer/text-shimmer.tsx'
import { failureCopy } from '../failure-copy.ts'
import { describeTopics } from '../topic-copy.ts'
import type { StudyActions } from '../use-study.ts'
import { TaskActions } from './task-actions.tsx'
import styles from './task-list.module.css'

const formatNames = { full: 'Examen completo', short: 'Examen corto', mistakes: 'Lo que fallo' }
const modeNames = { mock: 'simulacro', practice: 'con ayuda' }

const describe = ({ job }: BackgroundTask): string =>
  job.kind === 'cards'
    ? 'Tarjetas nuevas'
    : `${formatNames[job.request.format]}, ${modeNames[job.request.mode]}`

const describeScope = ({ job }: BackgroundTask, topics: readonly TopicChoice[]): string => {
  const { subject, topics: chosen } = job.kind === 'cards' ? job : job.request
  const options = topics.find((choice) => choice.subject === subject)?.options ?? []
  return chosen === null || chosen === undefined ? '' : `. ${describeTopics(options, chosen)}`
}

const TaskProgress = ({ status, reason }: BackgroundTask): ReactElement => {
  if (status === 'working') return <TextShimmer>El agente lo está preparando</TextShimmer>
  if (status === 'queued') return <p>En cola</p>
  return <p>{reason === null ? 'Listo' : failureCopy[reason]}</p>
}

export const TaskList = ({
  tasks,
  topics,
  request,
}: {
  readonly tasks: readonly BackgroundTask[]
  readonly topics: readonly TopicChoice[]
  readonly request: StudyActions['request']
}): ReactElement | null =>
  tasks.length === 0 ? null : (
    <section className={styles.tasks} aria-live="polite">
      <h2>En preparación</h2>
      <p>Puedes seguir con otra cosa mientras tanto.</p>
      <ul>
        {tasks.map((task) => (
          <li key={task.id}>
            <h3>
              {
                subjectNames[
                  task.job.kind === 'cards' ? task.job.subject : task.job.request.subject
                ]
              }
            </h3>
            <p>
              {describe(task)}
              {describeScope(task, topics)}
            </p>
            <TaskProgress {...task} />
            <TaskActions task={task} request={request} />
          </li>
        ))}
      </ul>
    </section>
  )
