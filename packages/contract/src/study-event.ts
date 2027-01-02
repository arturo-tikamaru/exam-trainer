import type { Answer } from './answer-schema.ts'
import type { ExamRequest, Subject } from './exam-schema.ts'
import type { Opinion } from './opinion-schema.ts'

export type StudyEvent =
  | { readonly type: 'exam-requested'; readonly request: ExamRequest }
  | { readonly type: 'exam-started' }
  | { readonly type: 'answer-given'; readonly questionId: string; readonly answer: Answer }
  | { readonly type: 'answer-cleared'; readonly questionId: string }
  | { readonly type: 'answer-rated'; readonly questionId: string; readonly isUnsure: boolean }
  | { readonly type: 'question-opened'; readonly position: number }
  | { readonly type: 'exam-submitted' }
  | { readonly type: 'closed' }
  | { readonly type: 'exams-visited' }
  | { readonly type: 'cards-visited' }
  | { readonly type: 'cards-requested'; readonly subject: Subject }
  | {
      readonly type: 'topics-chosen'
      readonly subject: Subject
      readonly topics: readonly string[]
    }
  | { readonly type: 'card-revealed' }
  | { readonly type: 'card-graded'; readonly isKnown: boolean }
  | { readonly type: 'report-opened' }
  | { readonly type: 'report-sent'; readonly text: string; readonly targetId: string }
  | { readonly type: 'report-closed' }
  | { readonly type: 'report-left' }
  | { readonly type: 'tickets-visited' }
  | {
      readonly type: 'question-judged'
      readonly questionId: string
      readonly opinion: Opinion | null
      readonly text: string
    }
