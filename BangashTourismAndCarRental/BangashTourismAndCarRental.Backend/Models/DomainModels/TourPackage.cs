using System.ComponentModel.DataAnnotations;

namespace BangashTourismAndCarRental.Backend.Models.DomainModels;

public class TourPackage
{
    [Key]
    public int TourId { get; set; }

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Location { get; set; } = string.Empty;

    public int DurationDays { get; set; }

    [Required]
    public decimal FixedPrice { get; set; }   // FULL TOUR PRICE

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public string? ImageUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}