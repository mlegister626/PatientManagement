using PatientApi.Entities;
using System.ComponentModel.DataAnnotations;

public class FoodDto
{
    [Required]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Calories { get; set; }
}