import type { CSSProperties } from 'react'
import { COLOR_PALETTE, RoundPhase, type ParticipantDto } from '../types'

interface Props {
  participant: ParticipantDto
  phase: number
  isSelf: boolean
  showKick?: boolean
  onKick?: () => void
}

export function ParticipantSeat({
  participant,
  phase,
  isSelf,
  showKick,
  onKick,
}: Props) {
  const color = COLOR_PALETTE[participant.colorIndex % COLOR_PALETTE.length]
  const initials = participant.displayName
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((w) => w[0]?.toUpperCase() ?? '')
    .join('')

  const revealed = phase === RoundPhase.Revealed
  const showPass = participant.isPass && (revealed || isSelf)
  let cardLabel = 'Waiting'
  let cardClass = 'card-slot empty'

  if (showPass) {
    cardLabel = '☕'
    cardClass = revealed ? 'card-slot pass revealed' : 'card-slot pass self-voted'
  } else if (revealed) {
    if (participant.cardValue != null) {
      cardLabel = String(participant.cardValue)
      cardClass = 'card-slot revealed'
    } else {
      cardLabel = 'No vote'
      cardClass = 'card-slot no-vote'
    }
  } else if (participant.hasVoted) {
    if (isSelf && participant.cardValue != null) {
      cardLabel = String(participant.cardValue)
      cardClass = 'card-slot self-voted'
    } else {
      cardLabel = '✓'
      cardClass = 'card-slot voted'
    }
  }

  return (
    <article
      className={`seat${isSelf ? ' self' : ''}`}
      style={{ '--seat-color': color } as CSSProperties}
    >
      <div className="seat-header">
        <span className="avatar" aria-hidden="true">
          {initials || '?'}
        </span>
        <div className="seat-meta">
          <span className="name">
            {participant.displayName}
            {isSelf ? ' (you)' : ''}
          </span>
          {participant.isDealer && <span className="dealer-badge">Dealer</span>}
        </div>
      </div>
      <div className={cardClass} aria-label={`Vote: ${cardLabel}`}>
        <span className="card-label">{cardLabel}</span>
      </div>
      {showKick && onKick && (
        <button
          type="button"
          className="btn kick-btn"
          onClick={onKick}
          aria-label={`Remove ${participant.displayName} from the room`}
        >
          Remove
        </button>
      )}
    </article>
  )
}