namespace BangashRentACar.Backend.Models;

public class TourPackage
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Days { get; set; }
}