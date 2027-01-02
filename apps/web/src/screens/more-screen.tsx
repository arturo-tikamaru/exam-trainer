import { useState, type ReactElement } from 'react'
import { Button } from '../components/arc/button/button.tsx'
import { ActionRow } from '../parts/action-row.tsx'
import { LogsRow } from '../parts/logs-row.tsx'
import { MaterialRow } from '../parts/material-row.tsx'
import { SectionNav } from '../parts/section-nav.tsx'
import { TicketList } from '../parts/ticket-list.tsx'
import { UpdateRow } from '../parts/update-row.tsx'
import styles from './choosing-cards-screen.module.css'
import type { ScreenProps } from './screen-props.ts'

const summarize = (total: number, open: number): string => {
  if (total === 0)
    return 'Si ves algo mal en una pregunta o una tarjeta, pulsa «Reportar un error» y saldrá aquí.'
  return `${total} en total, ${open} sin cerrar.`
}

export const MoreScreen = ({
  view: { tickets },
  send,
  request,
}: ScreenProps<'browsing-tickets'>): ReactElement => {
  const [isListing, setIsListing] = useState(false)
  const open = tickets.filter(({ closedAt }) => closedAt === null)
  return (
    <>
      <SectionNav current="more" send={send} />
      <main className={styles.page}>
        <h1>{isListing ? 'Errores que has reportado' : 'Más'}</h1>
        {isListing ? (
          <>
            <TicketList tickets={tickets} request={request} />
            <div>
              <Button
                variant="ghost"
                onClick={() => {
                  setIsListing(false)
                }}
              >
                Volver
              </Button>
            </div>
          </>
        ) : (
          <ul>
            <UpdateRow />
            <ActionRow
              title="Errores que has reportado"
              detail={summarize(tickets.length, open.length)}
            >
              <Button
                variant="secondary"
                disabled={tickets.length === 0}
                onClick={() => {
                  setIsListing(true)
                }}
              >
                Ver errores
              </Button>
            </ActionRow>
            <MaterialRow />
            <LogsRow />
          </ul>
        )}
        <p>El agente funciona con Claude Code, de Anthropic, y gasta de tu propia cuenta.</p>
      </main>
    </>
  )
}
