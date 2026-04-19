using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[Route("/api/[controller]")]
[ApiController]
public class RoomsController : ControllerBase
{
    public static List<Room> Rooms = new List<Room>()
    {
        new Room() {Id = 1, Name = "Room 1", Capacity = 100},
        new Room() {Id = 2, Name = "Room 2", Capacity = 45},
        new Room() {Id = 3, Name = "Room 3", Capacity = 25},
        new Room() {Id = 4, Name = "Room 4", Capacity = 15}
    };
    
    [HttpGet]
    public IActionResult Get([FromQuery] int minCapacity = 0)
    {
        return Ok(Rooms.Where(r => r.Capacity >= minCapacity));
    }


    [Route("{id:int}")]
    [HttpGet]
    public IActionResult GetById(int id, [FromQuery] int minCapacity = 0)
    {
        var room = Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
        {
            return NotFound();
        }
        return Ok(room);
    }

    [HttpPost]
    public IActionResult Post([FromBody] CreateRoomDto createRoomDto)
    {
        var room = new Room()
        {
            Id = Rooms.Count + 1,
            Name = createRoomDto.Name,
            Capacity = createRoomDto.Capacity
        };
        
        Rooms.Add(room);
        
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }
}