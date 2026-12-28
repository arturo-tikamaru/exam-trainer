import type { Subject } from '../shared/exam-schema.ts'

interface SubjectInfo {
  readonly examDate: string
  readonly examLabel: string
  readonly composition: string
}

export const subjects: Readonly<Record<Subject, SubjectInfo>> = {
  'coastal-planning': {
    examDate: '2027-01-07',
    examLabel: 'jueves 7 de enero',
    composition: '4 de teoría y 2 prácticas',
  },
  'physical-oceanography': {
    examDate: '2027-01-08',
    examLabel: 'viernes 8 de enero',
    composition: 'Test y vorticidad',
  },
  'cetacean-biology': {
    examDate: '2027-01-12',
    examLabel: 'martes 12 de enero',
    composition: '32 de test y 2 de desarrollo',
  },
}

const millisecondsPerDay = 86_400_000

export const daysUntil = (examDate: string, now: Date): number => {
  const today = Date.UTC(now.getFullYear(), now.getMonth(), now.getDate())
  return Math.max(0, Math.round((Date.parse(examDate) - today) / millisecondsPerDay))
}

export const daysLabel = (days: number): string => {
  if (days === 0) return 'Hoy'
  return days === 1 ? 'Mañana' : `${days} días`
}
