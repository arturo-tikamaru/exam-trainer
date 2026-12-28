import type { ActiveState } from '../shared/study-state.ts'

const msPerMinute = 60_000

export const pauseNotice = (paused: ActiveState, pausedAt: Date): string => {
  if (paused.name !== 'answering') return 'El agente solo puede cambiar preguntas y respuestas.'
  const minutes = Math.max(
    1,
    Math.round((paused.endsAt.getTime() - pausedAt.getTime()) / msPerMinute),
  )
  return `El reloj está parado. Al volver te quedarán ${minutes} min.`
}

export const returnLabel = ({ name }: ActiveState): string => {
  if (name === 'answering' || name === 'practicing') return 'Volver al examen'
  return name === 'studying-cards' ? 'Volver a las tarjetas' : 'Volver a la corrección'
}

export const hidesAnswers = (paused: ActiveState): boolean =>
  paused.name === 'studying-cards' ? !paused.isRevealed : paused.name !== 'reviewing'
