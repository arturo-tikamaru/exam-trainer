import { z } from 'zod'
import { keepError } from './keep-error.ts'

const packageSchema = z.object({ name: z.string(), bytes: z.number() })
const bytesPerKilobyte = 1_000
const bytesPerMegabyte = 1_000_000
const number = new Intl.NumberFormat('es', { maximumFractionDigits: 1 })

const describeSize = (bytes: number): string =>
  bytes < bytesPerMegabyte
    ? `${Math.ceil(bytes / bytesPerKilobyte)} KB`
    : `${number.format(bytes / bytesPerMegabyte)} MB`

export const packLogs = async (): Promise<string> => {
  try {
    const response = await fetch('/api/logs', {
      method: 'POST',
      headers: { 'content-type': 'application/json' },
      body: '{}',
    })
    if (!response.ok) throw new Error(`Packing the logs answered ${response.status}`)
    const { name, bytes } = packageSchema.parse(await response.json())
    return `Listo. Está en el escritorio: «${name}» (${describeSize(bytes)}).`
  } catch (error) {
    keepError(error)
    return 'No se ha podido crear el archivo. Prueba otra vez.'
  }
}
