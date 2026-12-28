import { useState, type ReactElement } from 'react'
import type { EssayQuestion } from '../../shared/exam-schema.ts'
import { Textarea } from '../components/arc/textarea/textarea.tsx'

const essayRows = 14

export const EssayForm = ({
  question,
  answer,
  onChange,
}: {
  readonly question: EssayQuestion
  readonly answer: string
  readonly onChange: (answer: string) => void
}): ReactElement => {
  const [text, setText] = useState(answer)
  const points = question.points.toLocaleString('es', { maximumFractionDigits: 2 })
  return (
    <Textarea
      label={`Tu respuesta. Vale ${points} puntos`}
      rows={essayRows}
      value={text}
      onChange={(event) => {
        setText(event.target.value)
        onChange(event.target.value)
      }}
    />
  )
}
