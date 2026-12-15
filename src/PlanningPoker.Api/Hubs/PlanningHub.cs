using Microsoft.AspNetCore.SignalR;
using PlanningPoker.Api.Domain;
using PlanningPoker.Api.Services;

namespace PlanningPoker.Api.Hubs;

public sealed class PlanningHub : Hub<IPlanningClient>
{
    private readonly IRoomStore _store;
    private readonly RoomService _rooms;
    private readonly ConnectionTracker _connections;
    private readonly RoomNotifier _notifier;

    public PlanningHub(
        IRoomStore store,
        RoomService rooms,
        ConnectionTracker connections,
        RoomNotifier notifier)
    {
        _store = store;
        _rooms = rooms;
        _connections = connections;
        _notifier = notifier;
    }

    public override async Task OnConnectedAsync()
    {
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token) ||
            !_store.TryResolveParticipant(token, out var room, out var participant) ||
            room is null || participant is null)
        {
            Context.Abort();
            return;
        }

        _connections.Add(Context.ConnectionId, room.Code, participant.Id);
        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(room.Code));
        _rooms.OnConnected(room, participant);
        await _notifier.BroadcastRoomState(room);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (_connections.TryGet(Context.ConnectionId, out var roomCode, out var participantId) &&
            _store.TryGetRoom(roomCode, out var room) && room is not null)
        {
            var participant = room.Participants.FirstOrDefault(p => p.Id == participantId);
            if (participant is not null)
            {
                _rooms.OnDisconnected(room, participant, _notifier.BroadcastRoomState);
            }
        }

        _connections.Remove(Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    public async Task SelectCard(int value)
    {
        if (!TryGetParticipant(out var room, out var participant))
        {
            return;
        }

        try
        {
            _rooms.SelectCard(room!, participant!, value);
            await _notifier.BroadcastRoomState(room!);
        }
        catch (RoomException ex)
        {
            await Clients.Caller.ReceiveError(ex.Message);
        }
    }

    public async Task SelectPass()
    {
        if (!TryGetParticipant(out var room, out var participant))
        {
            return;
        }

        try
        {
            _rooms.SelectPass(room!, participant!);
            await _notifier.BroadcastRoomState(room!);
        }
        catch (RoomException ex)
        {
            await Clients.Caller.ReceiveError(ex.Message);
        }
    }

    public async Task Reveal()
    {
        if (!TryGetParticipant(out var room, out var participant))
        {
            return;
        }

        try
        {
            _rooms.Reveal(room!, participant!);
            await _notifier.BroadcastRoomState(room!);
        }
        catch (RoomException ex)
        {
            await Clients.Caller.ReceiveError(ex.Message);
        }
    }

    public async Task NewRound()
    {
        if (!TryGetParticipant(out var room, out var participant))
        {
            return;
        }

        try
        {
            _rooms.NewRound(room!, participant!);
            await _notifier.BroadcastRoomState(room!);
        }
        catch (RoomException ex)
        {
            await Clients.Caller.ReceiveError(ex.Message);
        }
    }

    public async Task SetStory(string storyTitle)
    {
        if (!TryGetParticipant(out var room, out var participant))
        {
            return;
        }

        try
        {
            _rooms.SetStory(room!, participant!, storyTitle);
            await _notifier.BroadcastRoomState(room!);
        }
        catch (RoomException ex)
        {
            await Clients.Caller.ReceiveError(ex.Message);
        }
    }

    public async Task RestartTimer()
    {
        if (!TryGetParticipant(out var room, out var participant))
        {
            return;
        }

        try
        {
            _rooms.RestartVotingTimer(room!, participant!);
            await _notifier.BroadcastRoomState(room!);
        }
        catch (RoomException ex)
        {
            await Clients.Caller.ReceiveError(ex.Message);
        }
    }

    public async Task KickParticipant(Guid participantId)
    {
        if (!TryGetParticipant(out var room, out var participant))
        {
            return;
        }

        try
        {
            _rooms.KickParticipant(room!, participant!, participantId);
            var connectionIds = _connections.GetConnectionIdsForParticipant(room!.Code, participantId);
            foreach (var connectionId in connectionIds)
            {
                await Clients.Client(connectionId).ReceiveKicked("You were removed from the room by the dealer.");
                _connections.Remove(connectionId);
            }

            await _notifier.BroadcastRoomState(room);
            _rooms.MaybeRemoveEmptyRoom(room);
        }
        catch (RoomException ex)
        {
            await Clients.Caller.ReceiveError(ex.Message);
        }
    }

    private bool TryGetParticipant(out Room? room, out Participant? participant)
    {
        room = null;
        participant = null;
        if (!_connections.TryGet(Context.ConnectionId, out var roomCode, out var participantId))
        {
            return false;
        }

        if (!_store.TryGetRoom(roomCode, out room) || room is null)
        {
            return false;
        }

        participant = room.Participants.FirstOrDefault(p => p.Id == participantId);
        return participant is not null;
    }

    private string? GetAccessToken()
    {
        var http = Context.GetHttpContext();
        if (http is null)
        {
            return null;
        }

        if (http.Request.Query.TryGetValue("access_token", out var queryToken) &&
            !string.IsNullOrWhiteSpace(queryToken))
        {
            return queryToken.ToString();
        }

        var auth = http.Request.Headers.Authorization.ToString();
        if (auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return auth["Bearer ".Length..].Trim();
        }

        return null;
    }

    private static string GroupName(string roomCode) => $"room-{roomCode}";
}