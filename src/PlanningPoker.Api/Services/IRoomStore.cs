using PlanningPoker.Api.Domain;

namespace PlanningPoker.Api.Services;

public interface IRoomStore
{
    Room CreateRoom(string displayName, out Participant creator);
    bool TryGetRoom(string code, out Room? room);
    bool TryResolveParticipant(string token, out Room? room, out Participant? participant);
    void Touch(Room room);
    void RemoveRoom(string code);
    void RegisterParticipant(Room room, Participant participant);
    void UnregisterParticipant(Participant participant);
    IReadOnlyCollection<string> RoomCodes { get; }
}