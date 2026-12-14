import { DECK_VALUES } from '../types'

const COFFEE_ICON = '☕'

interface Props {
  selected: number | null
  passSelected: boolean
  onSelect: (value: number) => void
  onSelectPass: () => void
  disabled?: boolean
}

export function CardDock({
  selected,
  passSelected,
  onSelect,
  onSelectPass,
  disabled,
}: Props) {
  return (
    <div className="card-dock" role="group" aria-label="Story point options">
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
      <button
        type="button"
        className={`deck-card pass-card${passSelected ? ' selected' : ''}`}
        onClick={onSelectPass}
        disabled={disabled}
        aria-pressed={passSelected}
        aria-label="Pass — do not vote on this story"
        title="Pass (coffee)"
      >
        <span className="coffee-icon" aria-hidden="true">
          {COFFEE_ICON}
        </span>
      </button>
    </div>
  )
}