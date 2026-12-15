import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
} from '@microsoft/signalr'
import type { RoomSnapshotDto } from '../types'

export function createPlanningConnection(
  participantToken: string,
  onState: (snapshot: RoomSnapshotDto) => void,
  onError: (message: string) => void,
  onKicked?: (message: string) => void,
): HubConnection {
  const connection = new HubConnectionBuilder()
    .withUrl('/hubs/planning', {
      accessTokenFactory: () => participantToken,
    })
    .withAutomaticReconnect()
    .configureLogging(LogLevel.Information)
    .build()

  connection.on('ReceiveState', onState)
  connection.on('ReceiveError', onError)
  if (onKicked) {
    connection.on('ReceiveKicked', onKicked)
  }

  return connection
}

export async function startConnection(
  connection: HubConnection,
): Promise<void> {
  if (connection.state === HubConnectionState.Connected) {
    return
  }
  await connection.start()
}

export async function selectCard(
  connection: HubConnection,
  value: number,
): Promise<void> {
  await connection.invoke('SelectCard', value)
}

export async function selectPass(connection: HubConnection): Promise<void> {
  await connection.invoke('SelectPass')
}

export async function reveal(connection: HubConnection): Promise<void> {
  await connection.invoke('Reveal')
}

export async function newRound(connection: HubConnection): Promise<void> {
  await connection.invoke('NewRound')
}

export async function setStory(
  connection: HubConnection,
  storyTitle: string,
): Promise<void> {
  await connection.invoke('SetStory', storyTitle)
}

export async function restartTimer(connection: HubConnection): Promise<void> {
  await connection.invoke('RestartTimer')
}

export async function kickParticipant(
  connection: HubConnection,
  participantId: string,
): Promise<void> {
  await connection.invoke('KickParticipant', participantId)
}