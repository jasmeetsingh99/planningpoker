using System.Collections.Concurrent;

namespace PlanningPoker.Api.Services;

public sealed class ConnectionTracker
{
    private readonly ConcurrentDictionary<string, (string RoomCode, Guid ParticipantId)> _byConnection = new();
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> _roomConnections = new(StringComparer.OrdinalIgnoreCase);

    public void Add(string connectionId, string roomCode, Guid participantId)
    {
        _byConnection[connectionId] = (roomCode, participantId);
        var roomSet = _roomConnections.GetOrAdd(roomCode, _ => new ConcurrentDictionary<string, byte>());
        roomSet[connectionId] = 0;
    }

    public bool TryGet(string connectionId, out string roomCode, out Guid participantId)
    {
        if (_byConnection.TryGetValue(connectionId, out var entry))
        {
            roomCode = entry.RoomCode;
            participantId = entry.ParticipantId;
            return true;
        }

        roomCode = "";
        participantId = Guid.Empty;
        return false;
    }

    public void Remove(string connectionId)
    {
        if (_byConnection.TryRemove(connectionId, out var entry))
        {
            if (_roomConnections.TryGetValue(entry.RoomCode, out var roomSet))
            {
                roomSet.TryRemove(connectionId, out _);
            }
        }
    }

    public IEnumerable<string> GetConnectionIds(string roomCode)
    {
        if (_roomConnections.TryGetValue(roomCode, out var roomSet))
        {
            return roomSet.Keys.ToList();
        }

        return [];
    }

    public IReadOnlyList<string> GetConnectionIdsForParticipant(string roomCode, Guid participantId)
    {
        if (!_roomConnections.TryGetValue(roomCode, out var roomSet))
        {
            return [];
        }

        return roomSet.Keys
            .Where(id => _byConnection.TryGetValue(id, out var entry) &&
                         entry.RoomCode.Equals(roomCode, StringComparison.OrdinalIgnoreCase) &&
                         entry.ParticipantId == participantId)
            .ToList();
    }
}