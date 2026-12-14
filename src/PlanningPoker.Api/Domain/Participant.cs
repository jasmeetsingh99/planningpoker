namespace PlanningPoker.Api.Domain;

public sealed class Participant
{
    public required Guid Id { get; init; }
    public required string DisplayName { get; init; }
    public required string Token { get; init; }
    public int ColorIndex { get; set; }
    public int? Card { get; set; }
    public bool IsPass { get; set; }
    public int ConnectionCount { get; set; }

    public bool HasVoted => Card.HasValue || IsPass;
    public DateTimeOffset? DisconnectedAt { get; set; }
}