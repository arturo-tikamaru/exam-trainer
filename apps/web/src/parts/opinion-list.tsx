import type { ReactElement } from 'react'
import { opinionNames, type QuestionOpinion } from 'contract/opinion-schema.ts'
import { subjectNames } from 'contract/subject-names.ts'
import { Button } from '../components/arc/button/button.tsx'
import type { StudyActions } from '../use-study.ts'
import { ActionRow } from './action-row.tsx'

export const OpinionList = ({
  opinions,
  send,
}: {
  readonly opinions: readonly QuestionOpinion[]
  readonly send: StudyActions['send']
}): ReactElement => (
  <ul>
    {opinions.length === 0 ? <li>No queda ninguna nota.</li> : null}
    {opinions.map(({ questionId, subject, prompt, opinion, text }) => (
      <ActionRow
        key={questionId}
        title={`${opinionNames[opinion]}${text === '' ? '' : `: «${text}»`}`}
        detail={`${subjectNames[subject]}. ${prompt}`}
      >
        <Button
          variant="ghost"
          onClick={() => {
            send({ type: 'question-judged', questionId, opinion: null, text: '' })
          }}
        >
          Borrar
        </Button>
      </ActionRow>
    ))}
  </ul>
)
