const tokenKey = (roomCode: string) => `pp:${roomCode}:token`
const nameKey = (roomCode: string) => `pp:${roomCode}:name`

export function saveSession(
  roomCode: string,
  participantToken: string,
  displayName: string,
): void {
  sessionStorage.setItem(tokenKey(roomCode), participantToken)
  sessionStorage.setItem(nameKey(roomCode), displayName)
}

export function getParticipantToken(roomCode: string): string | null {
  return sessionStorage.getItem(tokenKey(roomCode))
}

export function clearParticipantSession(roomCode: string): void {
  sessionStorage.removeItem(tokenKey(roomCode))
}

export function getDisplayName(roomCode: string): string | null {
  return sessionStorage.getItem(nameKey(roomCode))
}

export function getLastDisplayName(): string | null {
  return sessionStorage.getItem('pp:lastDisplayName')
}

export function setLastDisplayName(name: string): void {
  sessionStorage.setItem('pp:lastDisplayName', name)
}