import { z } from 'zod'
import { keepError } from './keep-error.ts'

const addedSchema = z.object({ files: z.int() })
const badRequest = 400

export const addMaterial = async (file: File): Promise<string> => {
  try {
    const response = await fetch('/api/material', {
      method: 'POST',
      headers: { 'content-type': 'application/zip' },
      body: file,
    })
    if (response.status === badRequest)
      return 'Ese archivo no es de apuntes o está dañado. No se ha cambiado nada.'
    if (!response.ok) throw new Error(`Adding material answered ${response.status}`)
    const { files } = addedSchema.parse(await response.json())
    return `Listo, ${files} archivos añadidos. Los exámenes nuevos ya los usan.`
  } catch (error) {
    keepError(error)
    return 'No se ha podido añadir. Prueba otra vez.'
  }
}
