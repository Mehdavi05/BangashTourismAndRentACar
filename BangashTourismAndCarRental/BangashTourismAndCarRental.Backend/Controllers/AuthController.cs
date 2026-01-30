using BangashRentACar.Backend.Models.Dtos;
using BangashRentACar.Backend.Services;
using BangashTourismAndCarRental.Backend.Data;
using BangashTourismAndCarRental.Backend.Models.DomainModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BangashTourismAndCarRental.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;

    public AuthController(AppDbContext context, JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var admin = await _context.AdminUsers
            .FirstOrDefaultAsync(u => u.Email == request.Email && u.PasswordHash == request.Password);

        if (admin == null || admin.Role != "Admin")
            return Unauthorized("Invalid login or you are not an admin.");

        var token = _jwtService.GenerateToken(admin.Email, admin.Role);
        return Ok(new { token });
    }
}