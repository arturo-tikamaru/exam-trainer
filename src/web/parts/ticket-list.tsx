import type { ReactElement } from 'react'
import { subjectNames } from '../../shared/subject-names.ts'
import { Button } from '../components/arc/button/button.tsx'
import type { Study } from '../use-study.ts'
import { ActionRow } from './action-row.tsx'

const dateFormat = new Intl.DateTimeFormat('es', { day: 'numeric', month: 'long' })

export const TicketList = ({
  tickets,
  request,
}: {
  readonly tickets: Study['view']['tickets']
  readonly request: Study['request']
}): ReactElement => (
  <ul>
    {tickets.map(({ id, title, subject, openedAt, closedAt }) => (
      <ActionRow
        key={id}
        title={title}
        detail={`${subjectNames[subject]}, ${dateFormat.format(openedAt)}. ${closedAt === null ? 'Abierto' : 'Cerrado'}`}
      >
        {closedAt === null ? (
          <Button
            variant="ghost"
            onClick={() => {
              void request('tickets', { id, isClosing: true })
            }}
          >
            Cerrar
          </Button>
        ) : null}
        <Button
          variant="secondary"
          onClick={() => {
            void request('tickets', { id, isClosing: false })
          }}
        >
          Ver
        </Button>
      </ActionRow>
    ))}
  </ul>
)
