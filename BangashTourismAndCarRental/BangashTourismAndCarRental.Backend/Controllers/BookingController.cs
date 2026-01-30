using BangashRentACar.Backend.Models.Dtos;
using BangashTourismAndCarRental.Backend.Data;
using BangashTourismAndCarRental.Backend.Models.DomainModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BangashTourismAndCarRental.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize(Roles = "Customer")] // Only customers can book
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookingsController(AppDbContext context)
    {
        _context = context;
    }

    // POST: api/bookings
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> CreateBooking([FromBody] BookingCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Validate Car
        if (dto.BookingType == "CAR")
        {
            var car = await _context.Cars.FindAsync(dto.CarId);
            if (car == null || !car.IsAvailable)
                return BadRequest("Car not available.");

            car.IsAvailable = false; // lock the car
        }

        var booking = new Booking
        {
            BookingType = dto.BookingType,
            CustomerName = dto.CustomerName,
            CustomerPhone = dto.CustomerPhone,
            CustomerEmail = dto.CustomerEmail,
            Nationality = dto.Nationality,

            CarId = dto.CarId,   
            TourId = dto.TourId, 

            PickupDate = dto.PickupDate,
            DropoffDate = dto.DropoffDate,
            TotalAmount = dto.TotalAmount,

            BookingStatus = "Pending",
            PaymentStatus = "Unpaid",
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            booking.BookingId,
            Message = "Booking created successfully"
        });
    }

    // GET: api/bookings/my
    [HttpGet("my")]
    public async Task<IActionResult> GetMyBookings()
    {
        var username = User.Identity?.Name ?? "Guest";

        var bookings = await _context.Bookings
            .Include(b => b.Car)
            .Include(b => b.TourPackage)
            .Where(b => b.CustomerName == username)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return Ok(bookings);
    }
}
