using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BangashTourismAndCarRental.Backend.Models.DomainModels;
public class Booking
{
    [Key]
    public int BookingId { get; set; }

    [Required, MaxLength(20)]
    public string BookingType { get; set; } = string.Empty; // CAR / TOUR

    // Guest Info
    [Required, MaxLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string CustomerPhone { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? CustomerEmail { get; set; }

    [MaxLength(50)]
    public string? Nationality { get; set; }

    // Car Booking
    public int? CarId { get; set; }
    [ForeignKey(nameof(CarId))]
    public Car? Car { get; set; }

    public DateTime? PickupDate { get; set; }
    public DateTime? DropoffDate { get; set; }

    // Tour Booking
    public int? TourId { get; set; }
    
    [ForeignKey(nameof(TourId))]
    public TourPackage? TourPackage { get; set; }

    public DateTime? TourDate { get; set; }

    // Payment
    [Required]
    public decimal TotalAmount { get; set; }

    [MaxLength(30)]
    public string BookingStatus { get; set; } = "Pending";

    [MaxLength(30)]
    public string PaymentStatus { get; set; } = "Unpaid";

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
