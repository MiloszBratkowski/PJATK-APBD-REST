using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[Route("/api/[controller]")]
[ApiController]
public class ReservationsController : ControllerBase
{
    public static List<Reservation> _reservations = new List<Reservation>
    {
        new Reservation 
        { 
            Id = 1, 
            RoomId = 1, 
            OrganizerName = "Jan Kowalski", 
            Topic = "Spotkanie Zarządu", 
            Date = new DateTime(2026, 05, 10), 
            StartTime = new TimeSpan(09, 00, 00), 
            EndTime = new TimeSpan(10, 30, 00), 
            Status = Reservation.StatusEnum.Confirmed 
        },
        new Reservation 
        { 
            Id = 2, 
            RoomId = 2, 
            OrganizerName = "Anna Nowak", 
            Topic = "Szkolenie BHP", 
            Date = new DateTime(2026, 05, 10), 
            StartTime = new TimeSpan(11, 00, 00), 
            EndTime = new TimeSpan(14, 00, 00), 
            Status = Reservation.StatusEnum.Planned 
        },
        new Reservation 
        { 
            Id = 3, 
            RoomId = 1, 
            OrganizerName = "Marek Kwiatkowski", 
            Topic = "Prezentacja Projektu", 
            Date = new DateTime(2026, 05, 11), 
            StartTime = new TimeSpan(13, 00, 00), 
            EndTime = new TimeSpan(15, 00, 00), 
            Status = Reservation.StatusEnum.Confirmed 
        },
        new Reservation 
        { 
            Id = 4, 
            RoomId = 3, 
            OrganizerName = "Ewa Wiśniewska", 
            Topic = "Rekrutacja - Programista", 
            Date = new DateTime(2026, 05, 12), 
            StartTime = new TimeSpan(10, 00, 00), 
            EndTime = new TimeSpan(11, 00, 00), 
            Status = Reservation.StatusEnum.Cancelled 
        },
        new Reservation 
        { 
            Id = 5, 
            RoomId = 5, 
            OrganizerName = "Piotr Zieliński", 
            Topic = "Konferencja IT", 
            Date = new DateTime(2026, 05, 15), 
            StartTime = new TimeSpan(08, 00, 00), 
            EndTime = new TimeSpan(16, 00, 00), 
            Status = Reservation.StatusEnum.Confirmed 
        }
    };
    
    [HttpGet]
    public IActionResult Get(
        [FromQuery]int? roomId,
        [FromQuery]string? organizerName,
        [FromQuery]string? topic,
        [FromQuery]DateTime? date,
        [FromQuery]Reservation.StatusEnum? status
        )
    {
        IEnumerable<Reservation> reservations = _reservations;
        if (roomId != null) reservations = reservations.Where(r => r.RoomId == roomId);
        if (organizerName != null)  reservations = reservations.Where(r => r.OrganizerName == organizerName);
        if (topic != null) reservations = reservations.Where(r => r.Topic == topic);
        if (date != null) reservations = reservations.Where(r => r.Date == date);
        if (status != null) reservations = reservations.Where(r => r.Status == status);

        if (reservations.Count() == 0) return NoContent();
        return Ok(reservations);
    }

    [Route("{id:int}")]
    [HttpGet]
    public IActionResult GetById(int id)
    {
        var reservation = _reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null) return NotFound();
        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult Post([FromBody] Reservation reservation)
    {
        if (!IsRoomExists(reservation.RoomId)) return NotFound("Room is not exist");
        if (!IsRoomActive(reservation.RoomId)) return BadRequest("room is not active");
        if (IsReservationTimeCollision(reservation.RoomId, reservation.Date, reservation.StartTime,
                reservation.EndTime)) return Conflict("At that time is already booked another reservation.");
        
        
        reservation.Id = _reservations.Max(r => r.Id) + 1;
        
        _reservations.Add(reservation);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [Route("{id:int}")]
    [HttpPut]
    public IActionResult Put(int id, [FromBody] Reservation reservationStructure)
    {
        var reservation = _reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null) return NotFound();
        if (!IsRoomExists(reservationStructure.RoomId)) return NotFound("Room is not exist");
        if (!IsRoomActive(reservationStructure.RoomId)) return BadRequest("room is not active");
        if (IsReservationTimeCollision(reservationStructure.RoomId, reservationStructure.Date, reservationStructure.StartTime,
                reservationStructure.EndTime, id)) return Conflict("At that time is already booked another reservation.");

        
        reservation.RoomId = reservationStructure.RoomId;
        reservation.OrganizerName = reservationStructure.OrganizerName;
        reservation.Topic = reservationStructure.Topic;
        reservation.Date = reservationStructure.Date;
        reservation.StartTime = reservationStructure.StartTime;
        reservation.EndTime = reservationStructure.EndTime;
        reservation.Status = reservationStructure.Status;
        
        return Ok(reservation);
    }

    [Route("{id:int}")]
    [HttpDelete]
    public IActionResult Delete(int id)
    {
        
        var reseravtion = _reservations.FirstOrDefault(r => r.Id == id);
        if (reseravtion == null) return NotFound();
        
        _reservations.Remove(reseravtion);
        return NoContent();
    }

    private bool IsRoomExists(int id)
    {
        return RoomsController._rooms.Any(r => r.Id == id);
    }
    
    private bool IsRoomActive(int id)
    {
        return RoomsController._rooms.FirstOrDefault(r => r.Id == id)?.IsActive ?? false;
    }

    private bool IsReservationTimeCollision(int roomId, DateTime date, TimeSpan startTime, TimeSpan endTime, int? ignoreId = null)
    {
        var relevantReservations = _reservations.Where(r => 
            r.RoomId == roomId && 
            r.Date.Date == date.Date && 
            r.Status != Reservation.StatusEnum.Cancelled &&
            (ignoreId == null || r.Id != ignoreId)
            );
        
        foreach (var r in relevantReservations)
        {
            if (startTime < r.EndTime && endTime > r.StartTime) return true;
        }
        return false;
    }
}