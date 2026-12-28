import type { ReactElement } from 'react'
import { Button } from '../components/arc/button/button.tsx'
import { useUpdate, type Progress } from '../use-update.ts'
import { ActionRow } from './action-row.tsx'

const describe = (progress: Progress, version = ''): string =>
  ({
    searching: 'Buscando…',
    found: `Tienes la versión ${version} y hay una más nueva.`,
    latest: `Tienes la última versión, la ${version}.`,
    unreachable: 'No se ha podido comprobar. Mira si hay conexión a internet.',
    installing: 'Actualizando. No cierres la ventana.',
    failed: 'No se ha podido actualizar. Puedes seguir usando esta versión.',
  })[progress]

export const UpdateRow = (): ReactElement => {
  const { progress, version, search, install } = useUpdate()
  const canInstall = progress === 'found' || progress === 'failed'
  const isBusy = progress === 'searching' || progress === 'installing'
  return (
    <ActionRow title="Actualizaciones" detail={describe(progress, version)}>
      {canInstall ? (
        <Button onClick={install}>Actualizar</Button>
      ) : (
        <Button variant="secondary" disabled={isBusy} onClick={search}>
          Buscar actualizaciones
        </Button>
      )}
    </ActionRow>
  )
}
