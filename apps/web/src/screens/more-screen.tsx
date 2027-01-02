import { useState, type ReactElement } from 'react'
import { Button } from '../components/arc/button/button.tsx'
import { ActionRow } from '../parts/action-row.tsx'
import { LogsRow } from '../parts/logs-row.tsx'
import { MaterialRow } from '../parts/material-row.tsx'
import { OpinionList } from '../parts/opinion-list.tsx'
import { SectionNav } from '../parts/section-nav.tsx'
import { TicketList } from '../parts/ticket-list.tsx'
import { UpdateRow } from '../parts/update-row.tsx'
import styles from './choosing-cards-screen.module.css'
import type { ScreenProps } from './screen-props.ts'

const titles = {
  tickets: 'Errores que has reportado',
  opinions: 'Notas para los próximos exámenes',
} as const

type Listing = keyof typeof titles

const summarizeTickets = (total: number, open: number): string => {
  if (total === 0)
    return 'Si ves algo mal en una pregunta o una tarjeta, pulsa «Reportar un error» y saldrá aquí.'
  return `${total} en total, ${open} sin cerrar.`
}

const summarizeOpinions = (total: number): string => {
  if (total === 0)
    return 'Al revisar un examen puedes decir qué te ha parecido cada pregunta. Lo que digas saldrá aquí.'
  return `${total} en total. Claude las lee antes de preparar un examen. No cambian tu puntuación.`
}

export const MoreScreen = ({
  view: { tickets, opinions },
  send,
  request,
}: ScreenProps<'browsing-tickets'>): ReactElement => {
  const [listing, setListing] = useState<Listing>()
  const open = tickets.filter(({ closedAt }) => closedAt === null)
  const rows = [
    {
      id: 'tickets',
      detail: summarizeTickets(tickets.length, open.length),
      total: tickets.length,
      label: 'Ver errores',
    },
    {
      id: 'opinions',
      detail: summarizeOpinions(opinions.length),
      total: opinions.length,
      label: 'Ver notas',
    },
  ] as const
  return (
    <>
      <SectionNav current="more" send={send} />
      <main className={styles.page}>
        <h1>{listing === undefined ? 'Más' : titles[listing]}</h1>
        {listing === undefined ? (
          <ul>
            <UpdateRow />
            {rows.map(({ id, detail, total, label }) => (
              <ActionRow key={id} title={titles[id]} detail={detail}>
                <Button
                  variant="secondary"
                  disabled={total === 0}
                  onClick={() => {
                    setListing(id)
                  }}
                >
                  {label}
                </Button>
              </ActionRow>
            ))}
            <MaterialRow />
            <LogsRow />
          </ul>
        ) : (
          <>
            {listing === 'tickets' ? (
              <TicketList tickets={tickets} request={request} />
            ) : (
              <OpinionList opinions={opinions} send={send} />
            )}
            <div>
              <Button
                variant="ghost"
                onClick={() => {
                  setListing(undefined)
                }}
              >
                Volver
              </Button>
            </div>
          </>
        )}
        <p>El agente funciona con Claude Code, de Anthropic, y gasta de tu propia cuenta.</p>
      </main>
    </>
  )
}
