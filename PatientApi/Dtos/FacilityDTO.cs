using System.ComponentModel.DataAnnotations;

public class FacilityDto
{
    [Required]
    public int FacilityId { get; set; }
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}