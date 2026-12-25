using System.ComponentModel.DataAnnotations;
using PatientApi.Entities;

public class CreateFoodDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Calories must be a non-negative integer.")]
    public int Calories { get; set; }
}