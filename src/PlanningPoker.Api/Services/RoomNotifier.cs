using Microsoft.AspNetCore.SignalR;
using PlanningPoker.Api.Domain;
using PlanningPoker.Api.Hubs;

namespace PlanningPoker.Api.Services;

public sealed class RoomNotifier
{
    private readonly IHubContext<PlanningHub, IPlanningClient> _hub;
    private readonly ConnectionTracker _connections;

    public RoomNotifier(IHubContext<PlanningHub, IPlanningClient> hub, ConnectionTracker connections)
    {
        _hub = hub;
        _connections = connections;
    }

    public async Task BroadcastRoomState(Room room)
    {
        foreach (var connectionId in _connections.GetConnectionIds(room.Code))
        {
            if (!_connections.TryGet(connectionId, out _, out var participantId))
            {
                continue;
            }

            var snapshot = RoomSnapshotBuilder.Build(room, participantId);
            await _hub.Clients.Client(connectionId).ReceiveState(snapshot);
        }
    }
}