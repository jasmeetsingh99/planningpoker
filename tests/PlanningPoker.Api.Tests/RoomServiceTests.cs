using Microsoft.Extensions.Logging.Abstractions;
using PlanningPoker.Api.Domain;
using PlanningPoker.Api.Services;

namespace PlanningPoker.Api.Tests;

public class RoomServiceTests
{
    private readonly InMemoryRoomStore _store = new();
    private readonly RoomService _service;

    public RoomServiceTests()
    {
        _service = new RoomService(_store, NullLogger<RoomService>.Instance);
    }

    [Fact]
    public void SelectCard_RejectsInvalidDeckValue()
    {
        var (_, participant) = _service.CreateRoom("Alex");
        var room = GetRoomFor(participant);
        Assert.Throws<RoomException>(() => _service.SelectCard(room, participant, 4));
    }

    [Fact]
    public void NewRound_ClearsVotesButNotStory()
    {
        var (_, dealer) = _service.CreateRoom("Dealer");
        var room = GetRoomFor(dealer);
        _service.SetStory(room, dealer, "Story A");
        _service.SelectCard(room, dealer, 8);
        _service.Reveal(room, dealer);
        _service.NewRound(room, dealer);

        Assert.Equal(RoundPhase.Voting, room.Phase);
        Assert.Equal("Story A", room.StoryTitle);
        Assert.Null(dealer.Card);
    }

    [Fact]
    public void Reveal_RequiresDealer()
    {
        var (_, dealer) = _service.CreateRoom("Dealer");
        var room = GetRoomFor(dealer);
        var (_, member) = _service.JoinRoom(room.Code, "Member");
        Assert.Throws<RoomException>(() => _service.Reveal(room, member));
    }

    [Fact]
    public void SelectCard_ReplacesPreviousVote()
    {
        var (_, participant) = _service.CreateRoom("Voter");
        var room = GetRoomFor(participant);
        _service.SelectCard(room, participant, 3);
        _service.SelectCard(room, participant, 13);
        Assert.Equal(13, participant.Card);
    }

    private Room GetRoomFor(Participant participant)
    {
        foreach (var code in _store.RoomCodes)
        {
            if (_store.TryGetRoom(code, out var room) &&
                room!.Participants.Any(p => p.Id == participant.Id))
            {
                return room;
            }
        }

        throw new InvalidOperationException("Room not found.");
    }
}