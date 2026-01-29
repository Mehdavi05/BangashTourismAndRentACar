using Microsoft.AspNetCore.Mvc;
using BangashRentACar.Backend.Services;
using BangashRentACar.Backend.Models.Dtos;

namespace BangashRentACar.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwt;

        public AuthController(JwtService jwt)
        {
            _jwt = jwt;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Role))
                return BadRequest("Invalid login request");

            var token = _jwt.GenerateToken(request.Username, request.Role);

            return Ok(new { token });
        }
    }
}