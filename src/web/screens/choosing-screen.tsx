import { useState, type ReactElement } from 'react'
import type { ExamRequest } from '../../shared/exam-schema.ts'
import { isQueueFull } from '../../shared/task-schema.ts'
import { Button } from '../components/arc/button/button.tsx'
import { ExamChoices } from '../parts/exam-choices.tsx'
import { PastExams } from '../parts/past-exams.tsx'
import { SectionNav } from '../parts/section-nav.tsx'
import { TaskList } from '../parts/task-list.tsx'
import { TodayList } from '../parts/today-list.tsx'
import { TopicPicker } from '../parts/topic-picker.tsx'
import { UpdateNotice } from '../parts/update-notice.tsx'
import styles from './choosing-screen.module.css'
import { hasNoTopics } from '../topic-copy.ts'
import type { ScreenProps } from './screen-props.ts'

export const ChoosingScreen = ({
  view: { records, tasks, topics, today },
  send,
  request: post,
}: ScreenProps<'choosing'>): ReactElement => {
  const [request, setRequest] = useState<ExamRequest>({
    subject: 'coastal-planning',
    format: 'short',
    mode: 'mock',
  })
  const hasMistakes = records.some(
    ({ subject, hasMistakes: failed }) => subject === request.subject && failed,
  )
  const choice = topics.find(({ subject }) => subject === request.subject)
  return (
    <>
      <SectionNav current="exams" send={send} />
      <UpdateNotice />
      <main className={styles.page}>
        <section className={styles.form}>
          <h1>¿De qué te examinas hoy?</h1>
          <ExamChoices request={request} hasMistakes={hasMistakes} onChange={setRequest}>
            {choice === undefined ? null : (
              <TopicPicker key={request.subject} choice={choice} send={send} />
            )}
          </ExamChoices>
          <Button
            size="lg"
            disabled={isQueueFull(tasks) || hasNoTopics(topics, request.subject)}
            onClick={() => {
              send({ type: 'exam-requested', request })
            }}
          >
            Crear examen
          </Button>
        </section>
        <aside className={styles.side}>
          {today === null ? null : (
            <TodayList
              today={today}
              isBusy={tasks.some(({ job }) => job.kind === 'exam')}
              send={send}
              request={post}
            />
          )}
          <TaskList tasks={tasks} topics={topics} request={post} />
          <PastExams
            records={records}
            onOpen={(id) => {
              void post('records', { id })
            }}
          />
        </aside>
      </main>
    </>
  )
}
