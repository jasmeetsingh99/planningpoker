using System.Collections.Concurrent;
using PlanningPoker.Api.Domain;

namespace PlanningPoker.Api.Services;

public sealed class InMemoryRoomStore : IRoomStore
{
    private readonly ConcurrentDictionary<string, Room> _rooms = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, (string RoomCode, Guid ParticipantId)> _tokenIndex = new();

    public IReadOnlyCollection<string> RoomCodes => _rooms.Keys.ToList();

    public Room CreateRoom(string displayName, out Participant creator)
    {
        string code;
        do
        {
            code = Domain.RoomCodes.Generate();
        } while (_rooms.ContainsKey(code));

        var participantId = Guid.NewGuid();
        var token = Tokens.GenerateParticipantToken();
        creator = new Participant
        {
            Id = participantId,
            DisplayName = displayName,
            Token = token,
            ColorIndex = 0
        };

        var room = new Room
        {
            Code = code,
            DealerId = participantId
        };
        room.Participants.Add(creator);
        _rooms[code] = room;
        RegisterParticipant(room, creator);
        return room;
    }

    public void RegisterParticipant(Room room, Participant participant)
    {
        _tokenIndex[participant.Token] = (room.Code, participant.Id);
    }

    public void UnregisterParticipant(Participant participant)
    {
        _tokenIndex.TryRemove(participant.Token, out _);
    }

    public bool TryGetRoom(string code, out Room? room) => _rooms.TryGetValue(code, out room);

    public bool TryResolveParticipant(string token, out Room? room, out Participant? participant)
    {
        room = null;
        participant = null;
        if (!_tokenIndex.TryGetValue(token, out var index))
        {
            return false;
        }

        if (!_rooms.TryGetValue(index.RoomCode, out room))
        {
            return false;
        }

        participant = room.Participants.FirstOrDefault(p => p.Id == index.ParticipantId);
        return participant is not null;
    }

    public void Touch(Room room) => room.LastActivityAt = DateTimeOffset.UtcNow;

    public void RemoveRoom(string code)
    {
        if (_rooms.TryRemove(code, out var room))
        {
            foreach (var p in room.Participants)
            {
                _tokenIndex.TryRemove(p.Token, out _);
            }

            room.DealerGraceCts?.Cancel();
            room.DealerGraceCts?.Dispose();
        }
    }
}