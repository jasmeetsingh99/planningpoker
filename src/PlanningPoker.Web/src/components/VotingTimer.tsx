import { useEffect, useState } from 'react'
import { RoundPhase } from '../types'

interface Props {
  phase: number
  votingTimerEndsAt: string | null
}

function secondsRemaining(endsAt: string): number {
  const end = new Date(endsAt).getTime()
  return Math.max(0, Math.ceil((end - Date.now()) / 1000))
}

export function VotingTimer({ phase, votingTimerEndsAt }: Props) {
  const [seconds, setSeconds] = useState(() =>
    votingTimerEndsAt ? secondsRemaining(votingTimerEndsAt) : 0,
  )

  useEffect(() => {
    if (phase !== RoundPhase.Voting || !votingTimerEndsAt) {
      return
    }

    const tick = () => setSeconds(secondsRemaining(votingTimerEndsAt))
    tick()
    const id = window.setInterval(tick, 250)
    return () => window.clearInterval(id)
  }, [phase, votingTimerEndsAt])

  if (phase !== RoundPhase.Voting || !votingTimerEndsAt) {
    return null
  }

  const minutes = Math.floor(seconds / 60)
  const secs = seconds % 60
  const display = `${minutes}:${secs.toString().padStart(2, '0')}`
  const expired = seconds === 0

  return (
    <span
      className={`voting-timer${expired ? ' expired' : ''}`}
      aria-live="polite"
      aria-label={expired ? 'Voting timer expired; you can still vote' : `Voting timer ${display}`}
    >
      {expired ? "Time's up — you can still vote" : `Timer ${display}`}
    </span>
  )
}