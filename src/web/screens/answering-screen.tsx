import { useCallback, type ReactElement } from 'react'
import { QuestionPanel } from '../parts/question-panel.tsx'
import { TimeLeft } from '../parts/time-left.tsx'
import type { ScreenProps } from './screen-props.ts'

export const AnsweringScreen = ({ state, send }: ScreenProps<'answering'>): ReactElement => {
  const submit = useCallback((): void => {
    send({ type: 'exam-submitted' })
  }, [send])
  return (
    <QuestionPanel
      state={state}
      send={send}
      status={<TimeLeft endsAt={state.endsAt.getTime()} onTimeUp={submit} />}
    />
  )
}
