using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw5_s33103.Models;

namespace PJATK_APBD_Cw5_s33103.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        var filtered = DataStorage.Rooms.AsEnumerable();

        if (minCapacity.HasValue && minCapacity > 0)
        {
            filtered = filtered.Where(r => r.Capacity >= minCapacity.Value);
        }

        if (hasProjector.HasValue)
        {
            filtered = filtered.Where(r => r.HasProjector == hasProjector.Value);
        }

        if (activeOnly.HasValue && activeOnly.Value == true)
        {
            filtered = filtered.Where(r => r.IsActive == true);
        }
        
        return Ok(filtered.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var room = DataStorage.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
        {
            return NotFound("Room not found");
        }

        return Ok(room);
    }
    
    [HttpGet("building/{buildingCode}")]
    public IActionResult GetRoomsByBuildingCode([FromRoute] string buildingCode)
    {
        var filtered = DataStorage.Rooms.Where(room => room.BuildingCode == buildingCode);

        if (!filtered.Any())
        {
            return NotFound("Rooms not found");
        }
        
        
        return Ok(filtered);
    }

    [HttpPost]
    public IActionResult AddRoom([FromBody] Room room)
    {
        room.Id = DataStorage.roomsMaxId + 1;
        DataStorage.roomsMaxId += 1;
        DataStorage.Rooms.Add(room);
        
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateRoom([FromRoute] int id, [FromBody] Room room)
    {
        var roomToUpdate = DataStorage.Rooms.FirstOrDefault(r => r.Id == id);

        if (roomToUpdate == null)
        {
            return NotFound("Room not found");
        }
        
        roomToUpdate.Name = room.Name;
        roomToUpdate.BuildingCode = room.BuildingCode;
        roomToUpdate.Floor = room.Floor;
        roomToUpdate.Capacity = room.Capacity;
        roomToUpdate.HasProjector = room.HasProjector;
        roomToUpdate.IsActive = room.IsActive;
        return Ok(roomToUpdate);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteRoom([FromRoute] int id)
    {
        var room = DataStorage.Rooms.FirstOrDefault(r => r.Id == id);

        if (room == null)
        {
            return NotFound();
        }
        
        bool hasReservations = DataStorage.Reservations.Any(r => r.RoomId == id);
        if (hasReservations)
        {
            return Conflict("This room has reservation");
        }
        
        DataStorage.Rooms.Remove(room);
        return NoContent();
    }
    
}