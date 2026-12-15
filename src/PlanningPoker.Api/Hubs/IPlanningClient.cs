using PlanningPoker.Api.Contracts;

namespace PlanningPoker.Api.Hubs;

public interface IPlanningClient
{
    Task ReceiveState(RoomSnapshotDto snapshot);
    Task ReceiveError(string message);
    Task ReceiveKicked(string message);
}