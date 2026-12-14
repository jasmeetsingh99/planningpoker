using PlanningPoker.Api.Domain;
using PlanningPoker.Api.Services;

namespace PlanningPoker.Api.Tests;

public class RoomSnapshotBuilderTests
{
    [Fact]
    public void Build_HidesOtherVotesDuringVoting()
    {
        var dealerId = Guid.NewGuid();
        var voterId = Guid.NewGuid();
        var room = new Room { Code = "TESTCODE", DealerId = dealerId, Phase = RoundPhase.Voting };
        room.Participants.Add(new Participant
        {
            Id = dealerId,
            DisplayName = "Dealer",
            Token = "d1",
            ColorIndex = 0,
            Card = 5
        });
        room.Participants.Add(new Participant
        {
            Id = voterId,
            DisplayName = "Voter",
            Token = "v1",
            ColorIndex = 1,
            Card = 8
        });

        var viewerSnapshot = RoomSnapshotBuilder.Build(room, dealerId);
        var other = viewerSnapshot.Participants.Single(p => p.Id == voterId);
        Assert.True(other.HasVoted);
        Assert.Null(other.CardValue);

        var self = viewerSnapshot.Participants.Single(p => p.Id == dealerId);
        Assert.Equal(5, self.CardValue);
        Assert.False(viewerSnapshot.Average.HasVotes);
    }

    [Fact]
    public void Build_Revealed_ShowsAllValuesAndAverage()
    {
        var id = Guid.NewGuid();
        var room = new Room { Code = "TESTCODE", DealerId = id, Phase = RoundPhase.Revealed };
        room.Participants.Add(new Participant
        {
            Id = id,
            DisplayName = "A",
            Token = "t",
            ColorIndex = 0,
            Card = 5
        });
        room.Participants.Add(new Participant
        {
            Id = Guid.NewGuid(),
            DisplayName = "B",
            Token = "t2",
            ColorIndex = 1,
            Card = null
        });

        var snapshot = RoomSnapshotBuilder.Build(room, id);
        Assert.True(snapshot.Average.HasVotes);
        Assert.Equal("5", snapshot.Average.DisplayValue);
        Assert.Equal(1, snapshot.Average.VoteCount);
        Assert.Null(snapshot.Participants.First(p => p.DisplayName == "B").CardValue);
    }

    [Fact]
    public void Build_Revealed_PassDoesNotAffectAverage()
    {
        var id = Guid.NewGuid();
        var room = new Room { Code = "TESTCODE", DealerId = id, Phase = RoundPhase.Revealed };
        room.Participants.Add(new Participant
        {
            Id = id,
            DisplayName = "A",
            Token = "t",
            ColorIndex = 0,
            Card = 5
        });
        room.Participants.Add(new Participant
        {
            Id = Guid.NewGuid(),
            DisplayName = "Pass",
            Token = "t2",
            ColorIndex = 1,
            IsPass = true
        });

        var snapshot = RoomSnapshotBuilder.Build(room, id);
        Assert.Equal("5", snapshot.Average.DisplayValue);
        Assert.Equal(1, snapshot.Average.VoteCount);
        Assert.True(snapshot.Participants.First(p => p.DisplayName == "Pass").IsPass);
    }
}