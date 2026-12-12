import { DECK_VALUES } from '../types'

interface Props {
  selected: number | null
  onSelect: (value: number) => void
  disabled?: boolean
}

export function CardDock({ selected, onSelect, disabled }: Props) {
  return (
    <div className="card-dock" role="group" aria-label="Fibonacci deck">
      {DECK_VALUES.map((value) => (
        <button
          key={value}
          type="button"
          className={`deck-card${selected === value ? ' selected' : ''}`}
          onClick={() => onSelect(value)}
          disabled={disabled}
          aria-pressed={selected === value}
        >
          {value}
        </button>
      ))}
    </div>
  )
}