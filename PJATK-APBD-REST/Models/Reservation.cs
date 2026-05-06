using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Reservation
{
    public int Id {get; set;}
    
    [Required]
    public int RoomId {get; set;}
    
    [Required]
    public string OrganizerName {get; set;}
    
    [Required]
    public string Topic {get; set;}
    
    
    public DateTime Date {get; set;}
    
    
    public TimeSpan StartTime {get; set;}
    
    [EndTimeAfterStarTimeAnnotation]
    public TimeSpan EndTime {get; set;}
    
    
    public enum StatusEnum
    {
        Planned,
        Confirmed,
        Cancelled,
    }
    public StatusEnum Status {get; set;}
    
    
}