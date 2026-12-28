import type { ReactElement } from 'react'
import type { GuessResult } from '../../shared/exam-result.ts'

const roundingMargin = 0.005

const format = (value: number): string =>
  Math.abs(value).toLocaleString('es', { minimumFractionDigits: 1, maximumFractionDigits: 2 })

const describeGain = (points: number): string => {
  if (Math.abs(points) < roundingMargin) return 'Ni te sumó ni te restó.'
  return `Arriesgar te ${points > 0 ? 'sumó' : 'restó'} ${format(points)} puntos.`
}

export const GuessAdvice = ({
  guesses: { correct, wrong, points },
}: {
  readonly guesses: GuessResult
}): ReactElement => (
  <p>
    <strong>
      Contestaste {correct + wrong} con dudas y acertaste {correct}.
    </strong>{' '}
    {describeGain(points)} Si puedes descartar alguna opción, compensa contestar. Si no descartas
    ninguna, da igual.
  </p>
)
