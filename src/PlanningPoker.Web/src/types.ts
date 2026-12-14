export const RoundPhase = {
  Voting: 0,
  Revealed: 1,
} as const

export type RoundPhase = (typeof RoundPhase)[keyof typeof RoundPhase]

export interface ParticipantDto {
  id: string
  displayName: string
  colorIndex: number
  isDealer: boolean
  hasVoted: boolean
  cardValue: number | null
  isPass: boolean
}

export interface AverageDto {
  hasVotes: boolean
  displayValue: string | null
  voteCount: number
}

export interface RoomSnapshotDto {
  roomCode: string
  storyTitle: string
  phase: RoundPhase
  selfParticipantId: string
  isDealer: boolean
  participants: ParticipantDto[]
  average: AverageDto
  votedCount: number
  participantCount: number
  votingTimerEndsAt: string | null
}

export interface JoinRoomResponse {
  roomCode: string
  participantId: string
  participantToken: string
  isDealer: boolean
}

export const DECK_VALUES = [1, 2, 3, 5, 8] as const

export const COLOR_PALETTE = [
  '#2563eb',
  '#dc2626',
  '#16a34a',
  '#ca8a04',
  '#9333ea',
  '#0891b2',
  '#ea580c',
  '#be185d',
  '#4d7c0f',
  '#7c3aed',
]