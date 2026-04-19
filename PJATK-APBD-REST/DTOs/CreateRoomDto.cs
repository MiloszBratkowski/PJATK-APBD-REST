using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs;

public class CreateRoomDto
{
    [StringLength(100)]
    public string Name { get; set; }
    
    [Range(1, 100)]
    public int Capacity { get; set; }
}