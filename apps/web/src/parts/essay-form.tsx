import { useState, type ReactElement } from 'react'
import { essayOf, labelsOf, marksOf, type Answer } from 'contract/answer-schema.ts'
import type { EssayQuestion, Subject } from 'contract/exam-schema.ts'
import { Textarea } from '../components/arc/textarea/textarea.tsx'
import { DiagramForm } from './diagram-form.tsx'
import { SketchForm } from './sketch-form.tsx'

const essayRows = 14
const rowsUnderPicture = 6

export const EssayForm = ({
  question: { sketch, diagram, image, points },
  subject,
  answer,
  onChange,
}: {
  readonly question: EssayQuestion
  readonly subject: Subject
  readonly answer: Answer | undefined
  readonly onChange: (answer: Answer | undefined) => void
}): ReactElement => {
  const [draft, setDraft] = useState({
    essay: essayOf(answer),
    marks: marksOf(answer),
    labels: labelsOf(answer),
  })
  const { essay, marks, labels } = draft
  const isPractical = image !== null && (sketch ?? diagram) !== null
  const worth = `${points.toLocaleString('es', { maximumFractionDigits: 2 })} puntos`
  const save = (change: Partial<typeof draft>): void => {
    const next = { ...draft, ...change }
    setDraft(next)
    const isBlank =
      next.essay.trim() === '' && Object.keys({ ...next.marks, ...next.labels }).length === 0
    if (isBlank) onChange(undefined)
    else if (!isPractical) onChange(next.essay)
    else if (sketch === null) onChange({ essay: next.essay, labels: next.labels })
    else onChange({ essay: next.essay, marks: next.marks })
  }
  return (
    <>
      {image !== null && sketch !== null ? (
        <SketchForm
          photo={{ subject, image, sketch }}
          marks={marks}
          onChange={(nextMarks) => {
            save({ marks: nextMarks })
          }}
        />
      ) : null}
      {image !== null && diagram !== null ? (
        <DiagramForm
          picture={{ subject, image, diagram }}
          labels={labels}
          onChange={(nextLabels) => {
            save({ labels: nextLabels })
          }}
        />
      ) : null}
      <Textarea
        label={
          isPractical
            ? `Tu explicación. Con la imagen, vale ${worth}`
            : `Tu respuesta. Vale ${worth}`
        }
        rows={isPractical ? rowsUnderPicture : essayRows}
        value={essay}
        onChange={(event) => {
          save({ essay: event.target.value })
        }}
      />
    </>
  )
}
