using PlanningPoker.Api.Domain;

namespace PlanningPoker.Api.Services;

public sealed class RoomService
{
    public static readonly string[] ColorPalette =
    [
        "#2563eb", "#dc2626", "#16a34a", "#ca8a04", "#9333ea",
        "#0891b2", "#ea580c", "#be185d", "#4d7c0f", "#7c3aed"
    ];

    private const int MaxDisplayNameLength = 50;
    private const int MaxStoryLength = 200;
    private static readonly TimeSpan DealerGrace = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan MemberRemovalGrace = TimeSpan.FromSeconds(30);

    private readonly IRoomStore _store;
    private readonly ILogger<RoomService> _logger;

    public RoomService(IRoomStore store, ILogger<RoomService> logger)
    {
        _store = store;
        _logger = logger;
    }

    public static string NormalizeDisplayName(string displayName)
    {
        var name = displayName.Trim();
        if (string.IsNullOrEmpty(name))
        {
            throw new RoomException("Display name is required.");
        }

        if (name.Length > MaxDisplayNameLength)
        {
            throw new RoomException($"Display name cannot exceed {MaxDisplayNameLength} characters.");
        }

        return name;
    }

    public (Room Room, Participant Participant) CreateRoom(string displayName)
    {
        var name = NormalizeDisplayName(displayName);
        var room = _store.CreateRoom(name, out var creator);
        lock (room)
        {
            room.VotingTimerEndsAt = VotingTimer.Start();
        }

        _store.Touch(room);
        return (room, creator);
    }

    public (Room Room, Participant Participant) JoinRoom(string code, string displayName)
    {
        var name = NormalizeDisplayName(displayName);
        if (!_store.TryGetRoom(code, out var room) || room is null)
        {
            throw new RoomException("Room not found.");
        }

        lock (room)
        {
            var token = Tokens.GenerateParticipantToken();
            var participant = new Participant
            {
                Id = Guid.NewGuid(),
                DisplayName = name,
                Token = token,
                ColorIndex = room.Participants.Count % ColorPalette.Length
            };
            room.Participants.Add(participant);
            _store.RegisterParticipant(room, participant);
            _store.Touch(room);
            return (room, participant);
        }
    }

    public void SelectCard(Room room, Participant participant, int value)
    {
        if (!Deck.IsValid(value))
        {
            throw new RoomException("Invalid card value.");
        }

        lock (room)
        {
            participant.Card = value;
            participant.IsPass = false;
            _store.Touch(room);
        }
    }

    public void SelectPass(Room room, Participant participant)
    {
        lock (room)
        {
            participant.Card = null;
            participant.IsPass = true;
            _store.Touch(room);
        }
    }

    public void Reveal(Room room, Participant actor)
    {
        lock (room)
        {
            EnsureDealer(room, actor);
            room.Phase = RoundPhase.Revealed;
            _store.Touch(room);
        }
    }

    public void NewRound(Room room, Participant actor)
    {
        lock (room)
        {
            EnsureDealer(room, actor);
            room.Phase = RoundPhase.Voting;
            foreach (var p in room.Participants)
            {
                p.Card = null;
                p.IsPass = false;
            }

            room.VotingTimerEndsAt = VotingTimer.Start();
            _store.Touch(room);
        }
    }

    public void RestartVotingTimer(Room room, Participant actor)
    {
        lock (room)
        {
            EnsureDealer(room, actor);
            if (room.Phase != RoundPhase.Voting)
            {
                throw new RoomException("The timer can only be restarted while voting is in progress.");
            }

            room.VotingTimerEndsAt = VotingTimer.Start();
            _store.Touch(room);
        }
    }

    public Participant KickParticipant(Room room, Participant actor, Guid targetParticipantId)
    {
        lock (room)
        {
            EnsureDealer(room, actor);
            if (targetParticipantId == room.DealerId)
            {
                throw new RoomException("The dealer cannot be removed.");
            }

            if (targetParticipantId == actor.Id)
            {
                throw new RoomException("You cannot remove yourself.");
            }

            var target = room.Participants.FirstOrDefault(p => p.Id == targetParticipantId);
            if (target is null)
            {
                throw new RoomException("Participant not found.");
            }

            room.Participants.Remove(target);
            _store.UnregisterParticipant(target);
            _store.Touch(room);
            return target;
        }
    }

    public void SetStory(Room room, Participant actor, string storyTitle)
    {
        lock (room)
        {
            EnsureDealer(room, actor);
            var title = storyTitle.Trim();
            if (title.Length > MaxStoryLength)
            {
                throw new RoomException($"Story title cannot exceed {MaxStoryLength} characters.");
            }

            room.StoryTitle = title;
            _store.Touch(room);
        }
    }

    public void OnConnected(Room room, Participant participant)
    {
        lock (room)
        {
            participant.DisconnectedAt = null;
            participant.ConnectionCount++;
            CancelDealerGrace(room);
            _store.Touch(room);
        }
    }

    public void OnDisconnected(Room room, Participant participant, Func<Room, Task> onRoomChanged)
    {
        lock (room)
        {
            participant.ConnectionCount = Math.Max(0, participant.ConnectionCount - 1);
            if (participant.ConnectionCount > 0)
            {
                return;
            }

            participant.DisconnectedAt = DateTimeOffset.UtcNow;
            _store.Touch(room);

            if (participant.Id == room.DealerId)
            {
                ScheduleDealerGrace(room, onRoomChanged);
            }
            else
            {
                _ = ScheduleMemberRemoval(room, participant, onRoomChanged);
            }
        }
    }

    private async Task ScheduleMemberRemoval(Room room, Participant participant, Func<Room, Task> onRoomChanged)
    {
        await Task.Delay(MemberRemovalGrace);
        lock (room)
        {
            if (participant.ConnectionCount > 0)
            {
                return;
            }

            room.Participants.Remove(participant);
            _store.UnregisterParticipant(participant);
            _store.Touch(room);
        }

        await onRoomChanged(room);
        MaybeRemoveEmptyRoom(room);
    }

    private void ScheduleDealerGrace(Room room, Func<Room, Task> onRoomChanged)
    {
        CancelDealerGrace(room);
        room.DealerGraceCts = new CancellationTokenSource();
        var cts = room.DealerGraceCts;
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(DealerGrace, cts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            lock (room)
            {
                if (room.DealerId != room.Participants.FirstOrDefault(p => p.Id == room.DealerId)?.Id)
                {
                    return;
                }

                var dealer = room.Participants.FirstOrDefault(p => p.Id == room.DealerId);
                if (dealer is null || dealer.ConnectionCount > 0)
                {
                    return;
                }

                var nextDealer = room.Participants
                    .Where(p => p.ConnectionCount > 0)
                    .OrderBy(p => room.Participants.IndexOf(p))
                    .FirstOrDefault();

                if (nextDealer is null)
                {
                    return;
                }

                room.DealerId = nextDealer.Id;
                room.Participants.Remove(dealer);
                _store.UnregisterParticipant(dealer);
                _store.Touch(room);
            }

            await onRoomChanged(room);
        });
    }

    private static void CancelDealerGrace(Room room)
    {
        if (room.DealerGraceCts is null)
        {
            return;
        }

        room.DealerGraceCts.Cancel();
        room.DealerGraceCts.Dispose();
        room.DealerGraceCts = null;
    }

    private static void EnsureDealer(Room room, Participant actor)
    {
        if (actor.Id != room.DealerId)
        {
            throw new RoomException("Only the dealer can perform this action.");
        }
    }

    public void MaybeRemoveEmptyRoom(Room room)
    {
        lock (room)
        {
            if (room.Participants.Count == 0 || room.Participants.All(p => p.ConnectionCount == 0))
            {
                _store.RemoveRoom(room.Code);
            }
        }
    }

}

public sealed class RoomException : Exception
{
    public RoomException(string message) : base(message) { }
}