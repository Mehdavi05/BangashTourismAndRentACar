using System.ComponentModel.DataAnnotations;

namespace BangashRentACar.Backend.Models.Dtos;

public class BookingCreateDto
{
    public string BookingType { get; set; } = "CAR";

    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;

    public int? CarId { get; set; }     // ✅ nullable
    public int? TourId { get; set; }    // ✅ nullable

    public DateTime PickupDate { get; set; }
    public DateTime DropoffDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string PaymentStatus { get; set; } = "Unpaid";
    public string BookingStatus { get; set; } = "Pending";
    public string? Notes { get; set; }
}