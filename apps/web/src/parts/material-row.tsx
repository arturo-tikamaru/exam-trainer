import { useRef, useState, type ReactElement } from 'react'
import { addMaterial } from '../add-material.ts'
import { Button } from '../components/arc/button/button.tsx'
import { ActionRow } from './action-row.tsx'

export const MaterialRow = (): ReactElement => {
  const input = useRef<HTMLInputElement>(null)
  const [detail, setDetail] = useState(
    'Si Arturo te manda un archivo con apuntes o soluciones nuevas, añádelo aquí. Tus exámenes y tarjetas no cambian.',
  )
  const [isBusy, setIsBusy] = useState(false)
  const add = async (file: File): Promise<void> => {
    setIsBusy(true)
    setDetail(await addMaterial(file))
    setIsBusy(false)
  }
  return (
    <ActionRow title="Apuntes y soluciones" detail={detail}>
      <input
        ref={input}
        type="file"
        accept=".zip"
        hidden
        onChange={({ currentTarget: { files } }) => {
          const file = files?.item(0) ?? null
          if (file !== null) void add(file)
        }}
      />
      <Button
        variant="secondary"
        disabled={isBusy}
        onClick={() => {
          if (input.current === null) return
          input.current.value = ''
          input.current.click()
        }}
      >
        Añadir archivo
      </Button>
    </ActionRow>
  )
}
