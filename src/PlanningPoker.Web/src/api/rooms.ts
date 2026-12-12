import type { JoinRoomResponse } from '../types'

async function parseJson<T>(response: Response): Promise<T> {
  if (!response.ok) {
    const body = await response.json().catch(() => ({}))
    const message = (body as { error?: string }).error ?? response.statusText
    throw new Error(message)
  }
  return response.json() as Promise<T>
}

export async function createRoom(displayName: string): Promise<JoinRoomResponse> {
  const response = await fetch('/api/rooms', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ displayName }),
  })
  return parseJson(response)
}

export async function joinRoom(
  code: string,
  displayName: string,
): Promise<JoinRoomResponse> {
  const response = await fetch(`/api/rooms/${encodeURIComponent(code)}/join`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ displayName }),
  })
  return parseJson(response)
}