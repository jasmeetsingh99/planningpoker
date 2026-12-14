namespace PlanningPoker.Api.Domain;

public sealed class Room
{
    public required string Code { get; init; }
    public string StoryTitle { get; set; } = "";
    public RoundPhase Phase { get; set; } = RoundPhase.Voting;
    public Guid DealerId { get; set; }
    public List<Participant> Participants { get; } = [];
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset LastActivityAt { get; set; } = DateTimeOffset.UtcNow;
    public CancellationTokenSource? DealerGraceCts { get; set; }
    public DateTimeOffset? VotingTimerEndsAt { get; set; }
}