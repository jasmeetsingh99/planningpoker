namespace PlanningPoker.Api.Domain;

public static class VotingTimer
{
    public static readonly TimeSpan Duration = TimeSpan.FromSeconds(30);

    public static DateTimeOffset Start(DateTimeOffset? now = null) =>
        (now ?? DateTimeOffset.UtcNow) + Duration;
}