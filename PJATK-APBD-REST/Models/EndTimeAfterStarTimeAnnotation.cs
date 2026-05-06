using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class EndTimeAfterStarTimeAnnotation : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var reservation = (Reservation)validationContext.ObjectInstance;

        if (reservation.EndTime <= reservation.StartTime)
        {
            return new ValidationResult("EndTime must be later than StartTime.");
        }

        return ValidationResult.Success;
    }
    
}