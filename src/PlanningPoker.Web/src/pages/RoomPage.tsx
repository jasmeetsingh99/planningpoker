import { type FormEvent, useCallback, useEffect, useMemo, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { CardDock } from '../components/CardDock'
import { DealerControls } from '../components/DealerControls'
import { ParticipantSeat } from '../components/ParticipantSeat'
import { VotingTimer } from '../components/VotingTimer'
import { joinRoom } from '../api/rooms'
import {
  createPlanningConnection,
  newRound,
  reveal,
  selectCard,
  selectPass,
  setStory,
  startConnection,
} from '../signalr/planningHub'
import {
  getLastDisplayName,
  getParticipantToken,
  saveSession,
  setLastDisplayName,
} from '../storage/session'
import { RoundPhase, type RoomSnapshotDto } from '../types'
import type { HubConnection } from '@microsoft/signalr'

export function RoomPage() {
  const { code } = useParams<{ code: string }>()
  const roomCode = (code ?? '').toUpperCase()
  const [snapshot, setSnapshot] = useState<RoomSnapshotDto | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [connection, setConnection] = useState<HubConnection | null>(null)
  const [storyDraft, setStoryDraft] = useState('')
  const [joinName, setJoinName] = useState(getLastDisplayName() ?? '')
  const [needsJoin, setNeedsJoin] = useState(false)

  const selfId = snapshot?.selfParticipantId

  const mySelection = useMemo(() => {
    if (!snapshot || !selfId) return { card: null as number | null, pass: false }
    const me = snapshot.participants.find((p) => p.id === selfId)
    return { card: me?.cardValue ?? null, pass: me?.isPass ?? false }
  }, [snapshot, selfId])

  const connect = useCallback(async (token: string) => {
    if (!roomCode) return

    const hub = createPlanningConnection(
      token,
      (state) => {
        setSnapshot(state)
        setStoryDraft(state.storyTitle)
      },
      (message) => setError(message),
    )

    try {
      await startConnection(hub)
      setConnection(hub)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Could not connect.')
    }
  }, [roomCode])

  useEffect(() => {
    const token = getParticipantToken(roomCode)
    if (!token) {
      setNeedsJoin(true)
      return
    }
    setNeedsJoin(false)
    void connect(token)
    return () => {
      setConnection((current) => {
        void current?.stop()
        return null
      })
    }
  }, [roomCode, connect])

  async function handleJoinRoom(e: FormEvent) {
    e.preventDefault()
    setError(null)
    try {
      const result = await joinRoom(roomCode, joinName)
      setLastDisplayName(joinName)
      saveSession(roomCode, result.participantToken, joinName)
      setNeedsJoin(false)
      await connect(result.participantToken)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Could not join room.')
    }
  }

  async function handleSelect(value: number) {
    if (!connection) return
    try {
      await selectCard(connection, value)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Vote failed.')
    }
  }

  async function handleSelectPass() {
    if (!connection) return
    try {
      await selectPass(connection)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Pass failed.')
    }
  }

  async function handleReveal() {
    if (!connection) return
    await reveal(connection)
  }

  async function handleNewRound() {
    if (!connection) return
    await newRound(connection)
  }

  async function handleStoryCommit() {
    if (!connection || !snapshot?.isDealer) return
    if (storyDraft === snapshot.storyTitle) return
    await setStory(connection, storyDraft)
  }

  async function copyLink() {
    await navigator.clipboard.writeText(window.location.href)
  }

  if (!roomCode) {
    return <p className="error">Invalid room.</p>
  }

  return (
    <div className="page room-page">
      <header className="room-header">
        <div>
          <Link to="/" className="back-link">
            ← Home
          </Link>
          <h1>Room {roomCode}</h1>
        </div>
        <div className="room-header-actions">
          <button type="button" className="btn ghost" onClick={() => void copyLink()}>
            Copy link
          </button>
        </div>
      </header>

      {error && (
        <p className="error" role="alert">
          {error}
        </p>
      )}

      {needsJoin && (
        <form className="panel join-room-panel" onSubmit={(e) => void handleJoinRoom(e)}>
          <p>Enter your name to join this session.</p>
          <label className="field">
            <span>Display name</span>
            <input
              value={joinName}
              onChange={(e) => setJoinName(e.target.value)}
              maxLength={50}
              autoFocus
              required
            />
          </label>
          <button type="submit" className="btn primary" disabled={!joinName.trim()}>
            Join room
          </button>
        </form>
      )}

      {snapshot && (
        <>
          <section className="status-bar">
            <span>
              {snapshot.votedCount} of {snapshot.participantCount} voted
            </span>
            <VotingTimer
              phase={snapshot.phase}
              votingTimerEndsAt={snapshot.votingTimerEndsAt}
            />
            {snapshot.phase === RoundPhase.Revealed && (
              <span className="average">
                {snapshot.average.hasVotes ? (
                  <>
                    Average: <strong>{snapshot.average.displayValue}</strong> (
                    {snapshot.average.voteCount} votes)
                  </>
                ) : (
                  'No votes cast'
                )}
              </span>
            )}
          </section>

          {!snapshot.isDealer && snapshot.storyTitle && (
            <p className="story-readonly">
              <span className="label">Story:</span> {snapshot.storyTitle}
            </p>
          )}

          {snapshot.isDealer && (
            <DealerControls
              storyTitle={storyDraft}
              onStoryChange={setStoryDraft}
              onStoryCommit={() => void handleStoryCommit()}
              onReveal={() => void handleReveal()}
              onNewRound={() => void handleNewRound()}
            />
          )}

          <div className="seat-grid">
            {snapshot.participants.map((p) => (
              <ParticipantSeat
                key={p.id}
                participant={p}
                phase={snapshot.phase}
                isSelf={p.id === snapshot.selfParticipantId}
              />
            ))}
          </div>

          <CardDock
            selected={mySelection.card}
            passSelected={mySelection.pass}
            onSelect={(v) => void handleSelect(v)}
            onSelectPass={() => void handleSelectPass()}
          />
        </>
      )}

      {!snapshot && !error && <p className="muted">Connecting…</p>}
    </div>
  )
}