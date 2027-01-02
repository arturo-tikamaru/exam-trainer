import { useState, type ReactElement } from 'react'
import { essayOf, marksOf, type Answer, type Marks } from 'contract/answer-schema.ts'
import type { EssayQuestion, Subject } from 'contract/exam-schema.ts'
import { Textarea } from '../components/arc/textarea/textarea.tsx'
import { SketchForm } from './sketch-form.tsx'

const essayRows = 14
const rowsUnderPhoto = 6

export const EssayForm = ({
  question: { sketch, image, points },
  subject,
  answer,
  onChange,
}: {
  readonly question: EssayQuestion
  readonly subject: Subject
  readonly answer: Answer | undefined
  readonly onChange: (answer: Answer | undefined) => void
}): ReactElement => {
  const [essay, setEssay] = useState(essayOf(answer))
  const [marks, setMarks] = useState(marksOf(answer))
  const isMarkable = sketch !== null && image !== null
  const worth = `${points.toLocaleString('es', { maximumFractionDigits: 2 })} puntos`
  const save = (nextEssay: string, nextMarks: Marks): void => {
    setEssay(nextEssay)
    setMarks(nextMarks)
    const isBlank = nextEssay.trim() === '' && Object.keys(nextMarks).length === 0
    if (isBlank) onChange(undefined)
    else onChange(isMarkable ? { essay: nextEssay, marks: nextMarks } : nextEssay)
  }
  return (
    <>
      {isMarkable ? (
        <SketchForm
          photo={{ subject, image, sketch }}
          marks={marks}
          onChange={(nextMarks) => {
            save(essay, nextMarks)
          }}
        />
      ) : null}
      <Textarea
        label={
          isMarkable ? `Tu explicación. Con la foto, vale ${worth}` : `Tu respuesta. Vale ${worth}`
        }
        rows={isMarkable ? rowsUnderPhoto : essayRows}
        value={essay}
        onChange={(event) => {
          save(event.target.value, marks)
        }}
      />
    </>
  )
}
