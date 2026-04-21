using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw5_s33103.Models;

namespace PJATK_APBD_Cw5_s33103.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery] DateOnly? date, [FromQuery] Status? status, [FromQuery] int? roomId)
    {
        var filtered = DataStorage.Reservations.AsEnumerable();

        if (date.HasValue)
        {
            filtered = filtered.Where(res => res.Date == date.Value);
        }

        if (status.HasValue)
        {
            filtered = filtered.Where(r => r.status == status.Value);
        }

        if (roomId.HasValue)
        {
            filtered = filtered.Where(r => r.RoomId == roomId.Value);
        }
        
        return Ok(filtered.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var res = DataStorage.Reservations.FirstOrDefault(res => res.Id == id);

        if (res == null)
        {
            return NotFound("Reservation not found");
        }
        
        return Ok(res);
    }

    [HttpPost]
    public IActionResult AddReservation([FromBody] Reservation reservation)
    {
        if (reservation.EndTime <= reservation.StartTime)
        {
            return BadRequest("Endtime cannot be before starttime");
        }
        
        var room = DataStorage.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
        {
            return NotFound($"Room with ID {reservation.RoomId} does not exist");
        }

        if (!room.IsActive)
        {
            return BadRequest("Cannot reserve an inactive room");
        }

        bool hasConflict = DataStorage.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.StartTime < reservation.EndTime &&
            r.EndTime > reservation.StartTime);

        if (hasConflict)
        {
            return Conflict("The room is already reserved for this specified time");
        }
        
        reservation.Id = DataStorage.reservationsMaxId + 1;
        DataStorage.reservationsMaxId += 1;
        DataStorage.Reservations.Add(reservation);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateReservation(int id, [FromBody] Reservation reservation)
    {
        var resToUpdate = DataStorage.Reservations.FirstOrDefault(r => r.Id == id);

        if (resToUpdate == null)
        {
            return NotFound("Reservation not found");
        }

        if (reservation.EndTime <= reservation.StartTime)
        {
            return BadRequest("Endtime cannot be before starttime");
        }

        var room = DataStorage.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
        {
            return NotFound($"Room with ID {reservation.RoomId} does not exist");
        }

        if (!room.IsActive)
        {
            return BadRequest("Cannot reserve an inactive room");
        }

        bool hasConflict = DataStorage.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.StartTime < reservation.EndTime &&
            r.EndTime > reservation.StartTime);

        if (hasConflict)
        {
            return Conflict("The room is already reserved for this specified time");
        }

        resToUpdate.RoomId = reservation.RoomId;
        resToUpdate.OrganizerName = reservation.OrganizerName;
        resToUpdate.Topic = reservation.Topic;
        resToUpdate.Date = reservation.Date;
        resToUpdate.StartTime = reservation.StartTime;
        resToUpdate.EndTime = reservation.EndTime;
        resToUpdate.status = reservation.status;
        
        return Ok(resToUpdate);
    }
    
    [HttpDelete("{id:int}")]
    public IActionResult DeleteReservation(int id)
    {
        var resToRemove = DataStorage.Reservations.FirstOrDefault(r => r.Id == id);

        if (resToRemove == null)
        {
            return NotFound("Reservation not found");
        }

        DataStorage.Reservations.Remove(resToRemove);
        
        return NoContent();
    }
}