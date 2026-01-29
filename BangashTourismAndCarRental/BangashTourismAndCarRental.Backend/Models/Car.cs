namespace BangashRentACar.Backend.Models;

public class Car
{
    public int Id { get; set; }
    public string Name { get; set; } 
    public string Brand { get; set; } = string.Empty;
    
    public string Model { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; }
    
    public bool Available { get; set; }
}