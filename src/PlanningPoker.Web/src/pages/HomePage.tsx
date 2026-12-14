import { type FormEvent, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { createRoom, joinRoom } from '../api/rooms'
import { saveSession, setLastDisplayName, getLastDisplayName } from '../storage/session'

export function HomePage() {
  const navigate = useNavigate()
  const [displayName, setDisplayName] = useState(getLastDisplayName() ?? '')
  const [roomCode, setRoomCode] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [busy, setBusy] = useState(false)

  async function handleCreate(e: FormEvent) {
    e.preventDefault()
    await run(async () => {
      const result = await createRoom(displayName)
      persistAndGo(result.roomCode, result.participantToken, displayName)
    })
  }

  async function handleJoin(e: FormEvent) {
    e.preventDefault()
    const code = roomCode.trim().toUpperCase()
    if (!code) {
      setError('Enter a room code.')
      return
    }
    await run(async () => {
      const result = await joinRoom(code, displayName)
      persistAndGo(result.roomCode, result.participantToken, displayName)
    })
  }

  function persistAndGo(code: string, token: string, name: string) {
    setLastDisplayName(name)
    saveSession(code, token, name)
    navigate(`/room/${code}`)
  }

  async function run(action: () => Promise<void>) {
    setError(null)
    setBusy(true)
    try {
      await action()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Something went wrong.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <div className="page home-page">
      <header className="hero">
        <h1>Planning Poker</h1>
        <p>Fibonacci estimation for your team. No sign-in — share the room link.</p>
      </header>

      <section className="panel">
        <label className="field">
          <span>Display name</span>
          <input
            value={displayName}
            onChange={(e) => setDisplayName(e.target.value)}
            placeholder="Your name"
            maxLength={50}
            autoComplete="nickname"
            autoFocus
            required
          />
        </label>

        {error && <p className="error" role="alert">{error}</p>}

        <div className="home-actions">
          <form onSubmit={handleCreate}>
            <button type="submit" className="btn primary" disabled={busy || !displayName.trim()}>
              Create room
            </button>
          </form>

          <form className="join-form" onSubmit={handleJoin}>
            <input
              value={roomCode}
              onChange={(e) => setRoomCode(e.target.value.toUpperCase())}
              placeholder="Room code"
              maxLength={12}
              aria-label="Room code"
            />
            <button type="submit" className="btn secondary" disabled={busy || !displayName.trim()}>
              Join
            </button>
          </form>
        </div>
      </section>
    </div>
  )
}