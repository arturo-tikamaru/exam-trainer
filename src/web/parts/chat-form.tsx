import { useState, type ReactElement } from 'react'
import { Button } from '../components/arc/button/button.tsx'
import { Textarea } from '../components/arc/textarea/textarea.tsx'

const doubtRows = 2

export const ChatForm = ({
  isBusy,
  onAsk,
}: {
  readonly isBusy: boolean
  readonly onAsk: (doubt: string) => void
}): ReactElement => {
  const [doubt, setDoubt] = useState('')
  return (
    <form
      onSubmit={(event) => {
        event.preventDefault()
        onAsk(doubt.trim())
        setDoubt('')
      }}
    >
      <Textarea
        label="Otra duda"
        rows={doubtRows}
        value={doubt}
        onChange={(event) => {
          setDoubt(event.target.value)
        }}
      />
      <Button type="submit" disabled={isBusy || doubt.trim() === ''}>
        Preguntar
      </Button>
    </form>
  )
}
