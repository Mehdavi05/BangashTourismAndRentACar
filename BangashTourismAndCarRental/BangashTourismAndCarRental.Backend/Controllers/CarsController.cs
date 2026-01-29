using BangashRentACar.Backend.Data;
using BangashRentACar.Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BangashRentACar.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // JWT protected
public class CarsController : ControllerBase
{
    private readonly AppDbContext _context;

    public CarsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/cars
    [HttpGet]
    public async Task<IActionResult> GetCars()
    {
        var cars = await _context.Cars.ToListAsync();
        return Ok(cars);
    }

    // POST: api/cars (Admin only)
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddCar([FromBody] Car car)
    {
        _context.Cars.Add(car);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCars), new { id = car.Id }, car);
    }

    // PUT: api/cars/{id} (Admin only)
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCar(int id, [FromBody] Car updatedCar)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car == null) return NotFound();

        car.Name = updatedCar.Name;
        car.Brand = updatedCar.Brand;
        car.Model = updatedCar.Model;
        car.PricePerDay = updatedCar.PricePerDay;
        car.Available = updatedCar.Available;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/cars/{id} (Admin only)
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