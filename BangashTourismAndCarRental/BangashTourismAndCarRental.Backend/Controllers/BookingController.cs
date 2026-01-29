using BangashRentACar.Backend.Data;
using BangashRentACar.Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BangashRentACar.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")] // Only customers can book
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookingsController(AppDbContext context)
    {
        _context = context;
    }

    // POST: api/bookings
    [HttpPost]
    public async Task<IActionResult> Book([FromBody] Booking booking)
    {
        // Validate dates
        if (booking.FromDate >= booking.ToDate)
            return BadRequest("FromDate must be earlier than ToDate.");

        // Either CarId or TourPackageId must be set
        if (booking.CarId == null && booking.TourPackageId == null)
            return BadRequest("Booking must be for a Car or a Tour Package.");

        // If booking a car, check availability
        if (booking.CarId != null)
        {
            var car = await _context.Cars.FindAsync(booking.CarId);
            if (car == null || !car.Available)
                return BadRequest("Selected car is not available.");

            // Mark car as unavailable
            car.Available = false;
        }

        // If booking a tour package, check existence
        if (booking.TourPackageId != null)
        {
            var tour = await _context.TourPackages.FindAsync(booking.TourPackageId);
            if (tour == null)
                return BadRequest("Selected tour package does not exist.");
        }

        booking.CustomerName = User.Identity?.Name ?? "Guest"; // Save logged-in username
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return Ok(booking);
    }

    // GET: api/bookings (Customer sees own bookings)
    [HttpGet]
    public async Task<IActionResult> GetBookings()
    {
        var username = User.Identity?.Name;

        var bookings = await _context.Bookings
            .Include(b => b.CarId != null ? b.Car : null) // optional: load Car details
            .Include(b => b.TourPackageId != null ? b.TourPackage : null) // optional: load TourPackage
            .Where(b => b.CustomerName == username)
            .ToListAsync();

        return Ok(bookings);
    }
}
