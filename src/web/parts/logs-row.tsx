import { useState, type ReactElement } from 'react'
import { packLogs } from '../pack-logs.ts'
import { Button } from '../components/arc/button/button.tsx'
import { ActionRow } from './action-row.tsx'

const explanation =
  'Crea en el escritorio un archivo para mandárselo a Arturo por WeTransfer o correo. Lleva los fallos, tus exámenes y tarjetas, lo que le has escrito al agente, lo que ha hecho y contestado, y los errores que has reportado. No lleva tu nombre de usuario ni datos de tu cuenta.'

export const LogsRow = (): ReactElement => {
  const [detail, setDetail] = useState(explanation)
  const [isBusy, setIsBusy] = useState(false)
  const pack = async (): Promise<void> => {
    setIsBusy(true)
    setDetail(await packLogs())
    setIsBusy(false)
  }
  return (
    <ActionRow title="Registros y errores" detail={detail}>
      <Button
        variant="secondary"
        disabled={isBusy}
        onClick={() => {
          void pack()
        }}
      >
        Comprimir registros
      </Button>
    </ActionRow>
  )
}
