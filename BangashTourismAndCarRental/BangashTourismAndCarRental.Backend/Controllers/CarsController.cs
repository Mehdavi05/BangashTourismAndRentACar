using BangashTourismAndCarRental.Backend.Data;
using BangashTourismAndCarRental.Backend.Models.DomainModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BangashTourismAndCarRental.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly AppDbContext _context;

    public CarsController(AppDbContext context)
    {
        _context = context;
    }

    // ---------------- GET: api/cars ----------------
    // Allow anonymous access so customers can view cars without logging in
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetCars()
    {
        var cars = await _context.Cars
            .OrderBy(c => c.Name)
            .ToListAsync();
        return Ok(cars);
    }

    // ---------------- GET: api/cars/{id} ----------------
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCarById(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car == null)
            return NotFound();

        return Ok(car);
    }

    // ---------------- POST: api/cars (Admin only) ----------------
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddCar([FromBody] Car car)
    {
        if (car == null)
            return BadRequest("Invalid car data.");

        car.CreatedAt = DateTime.UtcNow;
        _context.Cars.Add(car);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCarById), new { id = car.CarId }, car);
    }

    // ---------------- PUT: api/cars/{id} (Admin only) ----------------
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCar(int id, [FromBody] Car updatedCar)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car == null) return NotFound();

        car.Name = updatedCar.Name;
        car.Brand = updatedCar.Brand;
        car.Model = updatedCar.Model;
        car.Category = updatedCar.Category;
        car.PricePerDay = updatedCar.PricePerDay;
        car.IsAvailable = updatedCar.IsAvailable;
        car.Description = updatedCar.Description;
        car.ImageUrl = updatedCar.ImageUrl;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // ---------------- DELETE: api/cars/{id} (Admin only) ----------------
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCar(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car == null) return NotFound();

        _context.Cars.Remove(car);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
