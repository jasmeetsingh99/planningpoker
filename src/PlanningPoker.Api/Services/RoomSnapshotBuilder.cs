using PlanningPoker.Api.Contracts;
using PlanningPoker.Api.Domain;

namespace PlanningPoker.Api.Services;

public static class RoomSnapshotBuilder
{
    public static RoomSnapshotDto Build(Room room, Guid viewerParticipantId)
    {
        var average = AverageCalculator.Compute(room.Participants.Select(p => p.Card));
        var averageDto = room.Phase == RoundPhase.Revealed
            ? new AverageDto(
                average.HasVotes,
                average.HasVotes ? AverageCalculator.Format(average.Value!.Value) : null,
                average.VoteCount)
            : new AverageDto(false, null, 0);

        var participants = room.Participants.Select(p =>
        {
            var isSelf = p.Id == viewerParticipantId;
            var hasVoted = p.Card.HasValue;
            int? cardValue = null;
            if (room.Phase == RoundPhase.Revealed)
            {
                cardValue = p.Card;
            }
            else if (isSelf)
            {
                cardValue = p.Card;
            }

            return new ParticipantDto(
                p.Id,
                p.DisplayName,
                p.ColorIndex,
                p.Id == room.DealerId,
                hasVoted,
                cardValue);
        }).ToList();

        var votedCount = room.Participants.Count(p => p.Card.HasValue);

        return new RoomSnapshotDto(
            room.Code,
            room.StoryTitle,
            room.Phase,
            viewerParticipantId,
            viewerParticipantId == room.DealerId,
            participants,
            averageDto,
            votedCount,
            room.Participants.Count);
    }
}