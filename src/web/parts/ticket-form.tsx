import { useState, type ReactElement } from 'react'
import type { ActiveState } from '../../shared/study-state.ts'
import { Button } from '../components/arc/button/button.tsx'
import { Textarea } from '../components/arc/textarea/textarea.tsx'
import type { StudyActions } from '../use-study.ts'
import { ReportTarget, reportTargets } from './report-target.tsx'
import styles from './ticket-form.module.css'

const textRows = 3

export const TicketForm = ({
  paused,
  ticketTarget,
  isBusy,
  send,
}: {
  readonly paused: ActiveState
  readonly ticketTarget: string | undefined
  readonly isBusy: boolean
  readonly send: StudyActions['send']
}): ReactElement => {
  const { targets, current } = reportTargets(paused)
  const [chosen, setChosen] = useState(current)
  const [text, setText] = useState('')
  return (
    <form
      className={styles.form}
      onSubmit={(event) => {
        event.preventDefault()
        send({ type: 'report-sent', text: text.trim(), targetId: ticketTarget ?? chosen })
        setText('')
      }}
    >
      {ticketTarget === undefined ? (
        <ReportTarget targets={targets} value={chosen} onChange={setChosen} />
      ) : null}
      <Textarea
        label={ticketTarget === undefined ? 'Cuéntame qué está mal' : 'Tu respuesta'}
        rows={textRows}
        value={text}
        onChange={(event) => {
          setText(event.target.value)
        }}
      />
      <Button type="submit" disabled={isBusy || text.trim() === ''}>
        Enviar
      </Button>
    </form>
  )
}
