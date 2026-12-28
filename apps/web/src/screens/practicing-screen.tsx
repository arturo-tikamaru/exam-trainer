import type { ReactElement } from 'react'
import { DoubtChat } from '../parts/doubt-chat.tsx'
import { QuestionPanel } from '../parts/question-panel.tsx'
import styles from './reviewing-screen.module.css'
import type { ScreenProps } from './screen-props.ts'

export const PracticingScreen = ({
  state,
  view,
  send,
  request,
}: ScreenProps<'practicing'>): ReactElement => {
  const { exam, position } = state
  const question = exam.questions.at(position)
  if (question === undefined) throw new Error(`No question at position ${position}`)
  return (
    <div className={styles.page}>
      <QuestionPanel state={state} send={send} status={<strong>Con ayuda</strong>} />
      <DoubtChat question={question} number={position + 1} doubts={view.doubts} request={request} />
    </div>
  )
}
