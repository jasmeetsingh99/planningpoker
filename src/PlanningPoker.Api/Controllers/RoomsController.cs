using Microsoft.AspNetCore.Mvc;
using PlanningPoker.Api.Contracts;
using PlanningPoker.Api.Services;

namespace PlanningPoker.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public sealed class RoomsController : ControllerBase
{
    private readonly RoomService _rooms;

    public RoomsController(RoomService rooms)
    {
        _rooms = rooms;
    }

    [HttpPost]
    public ActionResult<JoinRoomResponse> CreateRoom([FromBody] CreateRoomRequest request)
    {
        try
        {
            var (room, participant) = _rooms.CreateRoom(request.DisplayName);
            return Ok(ToResponse(room, participant));
        }
        catch (RoomException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{code}/join")]
    public ActionResult<JoinRoomResponse> JoinRoom(string code, [FromBody] JoinRoomRequest request)
    {
        try
        {
            var (room, participant) = _rooms.JoinRoom(code, request.DisplayName);
            return Ok(ToResponse(room, participant));
        }
        catch (RoomException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    private static JoinRoomResponse ToResponse(Domain.Room room, Domain.Participant participant) =>
        new(
            room.Code,
            participant.Id,
            participant.Token,
            participant.Id == room.DealerId);
}