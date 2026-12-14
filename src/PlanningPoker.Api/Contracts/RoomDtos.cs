using PlanningPoker.Api.Domain;

namespace PlanningPoker.Api.Contracts;

public sealed record CreateRoomRequest(string DisplayName);

public sealed record JoinRoomRequest(string DisplayName);

public sealed record JoinRoomResponse(
    string RoomCode,
    Guid ParticipantId,
    string ParticipantToken,
    bool IsDealer);

public sealed record ParticipantDto(
    Guid Id,
    string DisplayName,
    int ColorIndex,
    bool IsDealer,
    bool HasVoted,
    int? CardValue,
    bool IsPass);

public sealed record AverageDto(bool HasVotes, string? DisplayValue, int VoteCount);

public sealed record RoomSnapshotDto(
    string RoomCode,
    string StoryTitle,
    RoundPhase Phase,
    Guid SelfParticipantId,
    bool IsDealer,
    IReadOnlyList<ParticipantDto> Participants,
    AverageDto Average,
    int VotedCount,
    int ParticipantCount,
    DateTimeOffset? VotingTimerEndsAt);