using System.ComponentModel.DataAnnotations;

namespace BangashTourismAndCarRental.Backend.Models.DomainModels;

public class Car
{
    [Key]
    public int CarId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Brand { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Model { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required]
    public decimal PricePerDay { get; set; }

    public bool IsAvailable { get; set; } = true;

    public string? Description { get; set; } 

    public string? ImageUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}