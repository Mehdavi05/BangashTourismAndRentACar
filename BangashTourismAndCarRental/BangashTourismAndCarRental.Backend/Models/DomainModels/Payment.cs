using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BangashTourismAndCarRental.Backend.Models.DomainModels;

public class Payment
{
    [Key]
    public int PaymentId { get; set; }

    [Required]
    public int BookingId { get; set; }

    [ForeignKey(nameof(BookingId))]
    public Booking Booking { get; set; } = null!;

    [Required, MaxLength(50)]
    public string PaymentMethod { get; set; } = string.Empty;

    [Required]
    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    public string? TransactionRef { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "Success";
}