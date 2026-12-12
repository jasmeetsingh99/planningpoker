interface Props {
  storyTitle: string
  onStoryChange: (value: string) => void
  onStoryCommit: () => void
  onReveal: () => void
  onNewRound: () => void
  revealDisabled?: boolean
}

export function DealerControls({
  storyTitle,
  onStoryChange,
  onStoryCommit,
  onReveal,
  onNewRound,
  revealDisabled,
}: Props) {
  return (
    <div className="dealer-controls">
      <label className="field story-field">
        <span>Current story</span>
        <div className="story-row">
          <input
            value={storyTitle}
            onChange={(e) => onStoryChange(e.target.value)}
            onBlur={onStoryCommit}
            maxLength={200}
            placeholder="What are we estimating?"
          />
        </div>
      </label>
      <div className="dealer-buttons">
        <button type="button" className="btn primary" onClick={onReveal} disabled={revealDisabled}>
          Reveal cards
        </button>
        <button type="button" className="btn secondary" onClick={onNewRound}>
          New round
        </button>
      </div>
    </div>
  )
}