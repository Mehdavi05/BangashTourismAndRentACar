namespace BangashRentACar.Backend.Models;

public class Booking
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }

    public int? CarId { get; set; }
    public Car? Car { get; set; }

    public int? TourPackageId { get; set; }
    public TourPackage? TourPackage { get; set; }
}
