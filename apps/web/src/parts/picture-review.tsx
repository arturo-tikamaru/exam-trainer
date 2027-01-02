import type { ReactElement } from 'react'
import { labelsOf, marksOf, type Answer } from 'contract/answer-schema.ts'
import type { QuestionResult } from 'contract/exam-result.ts'
import type { Question, Subject } from 'contract/exam-schema.ts'
import { DiagramReview } from './diagram-review.tsx'
import { SketchReview } from './sketch-review.tsx'
import { StudyImage } from './study-image.tsx'

export const PictureReview = ({
  question,
  subject,
  answer,
  result: { zones, boxes },
}: {
  readonly question: Question
  readonly subject: Subject
  readonly answer: Answer | undefined
  readonly result: QuestionResult
}): ReactElement => {
  const { image } = question
  if (question.kind === 'essay' && image !== null) {
    const { sketch, diagram } = question
    if (sketch !== null)
      return (
        <SketchReview photo={{ subject, image, sketch }} marks={marksOf(answer)} results={zones} />
      )
    if (diagram !== null)
      return (
        <DiagramReview
          picture={{ subject, image, diagram }}
          labels={labelsOf(answer)}
          results={boxes}
        />
      )
  }
  return <StudyImage subject={subject} name={image} />
}
