using System.ComponentModel.DataAnnotations;

namespace BangashTourismAndCarRental.Backend.Models.DomainModels;

public class WhatsAppLead
{
    [Key]
    public int LeadId { get; set; }

    [Required, MaxLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string InquiryType { get; set; } // Car / Tour

    public string? Message { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = "New";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}