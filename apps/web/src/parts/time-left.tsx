import { useEffect, useState, type ReactElement } from 'react'

const tickMs = 1_000
const secondsPerMinute = 60

export const TimeLeft = ({
  endsAt,
  onTimeUp,
}: {
  readonly endsAt: number
  readonly onTimeUp: () => void
}): ReactElement => {
  const [now, setNow] = useState(Date.now)
  const seconds = Math.max(0, Math.ceil((endsAt - now) / tickMs))

  useEffect(() => {
    const timer = setInterval(() => {
      setNow(Date.now())
    }, tickMs)
    return () => {
      clearInterval(timer)
    }
  }, [])

  useEffect(() => {
    if (seconds === 0) onTimeUp()
  }, [seconds, onTimeUp])

  const minutes = Math.floor(seconds / secondsPerMinute)
  return (
    <time role="timer" aria-label="Tiempo que queda">
      {minutes}:{String(seconds % secondsPerMinute).padStart(2, '0')}
    </time>
  )
}
