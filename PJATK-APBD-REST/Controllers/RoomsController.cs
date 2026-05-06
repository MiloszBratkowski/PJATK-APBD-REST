using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[Route("/api/[controller]")]
[ApiController]
public class RoomsController : ControllerBase
{
    public static List<Room> _rooms = new List<Room>()
    {
        new Room { Id = 1, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 20, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Lab 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Meeting Room", BuildingCode = "A", Floor = 1, Capacity = 10, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Small Office", BuildingCode = "C", Floor = 3, Capacity = 5, HasProjector = false, IsActive = false },
        new Room { Id = 5, Name = "Lecture Hall", BuildingCode = "B", Floor = 0, Capacity = 100, HasProjector = true, IsActive = true }
        
    };
    
    [HttpGet]
    public IActionResult Get(
        [FromQuery] int? minCapacity,  
        [FromQuery] int? maxCapacity,
        [FromQuery] int? floor, 
        [FromQuery] bool? isActive,
        [FromQuery] bool? hasProjector
        )
    {
        IEnumerable<Room> rooms = _rooms;
        if (minCapacity != null) rooms = rooms.Where(r => r.Capacity >= minCapacity);
        if (maxCapacity != null) rooms = rooms.Where(r => r.Capacity <= maxCapacity);
        if (floor != null) rooms = rooms.Where(r => r.Floor == floor);
        if (isActive != null) rooms = rooms.Where(r => r.IsActive == isActive);
        if (hasProjector != null) rooms = rooms.Where(r => r.HasProjector == hasProjector);
        if (rooms.Count() == 0) return NotFound();
        return Ok(rooms);
    }


    [Route("{id:int}")]
    [HttpGet]
    public IActionResult GetById(int id, [FromQuery] int minCapacity = 0)
    {
        var room = _rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();
        return Ok(room);
    }
    
    
    [Route("building/{buildingCode}")]
    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetByBuilding(string buildingCode)
    {
        var rooms = _rooms.Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase));
        if (rooms.Count() == 0) return NotFound();
        return Ok(rooms);
    }

    [HttpPost]
    public IActionResult Post([FromBody] Room room)
    {
        room.Id = _rooms.Max(r => r.Id) + 1;
        
        _rooms.Add(room);
        
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [Route("{id:int}")]
    [HttpPut]
    public IActionResult Put(int id, [FromBody] Room roomStruct)
    {
        var room = _rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();
        
        room.Name = roomStruct.Name;
        room.BuildingCode = roomStruct.BuildingCode;
        room.Floor = roomStruct.Floor;
        room.Capacity = roomStruct.Capacity;
        room.IsActive = roomStruct.IsActive;
        room.HasProjector = roomStruct.HasProjector;
        
        return Ok(room);
    }

    [Route("{id:int}")]
    [HttpDelete]
    public IActionResult Delete(int id)
    {
        var room = _rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();
        if (IsFutureReservation(room.Id)) return Conflict("That room has future reservation.");

        _rooms.Remove(room);
        return NoContent();
    }

    private bool IsFutureReservation(int roomId)
    {
        var relevantReservations = ReservationsController._reservations.Where(r => r.RoomId == roomId);
        
        foreach (var relevantReservation in relevantReservations)
        {
            if(relevantReservation.Date > DateTime.Today) return true;
            if(relevantReservation.Date == DateTime.Today && relevantReservation.StartTime > DateTime.Now.TimeOfDay) return true;
            
        }
        return false;
    }
}