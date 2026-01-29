using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BangashRentACar.Backend.Services;

namespace BangashRentACar.Backend.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentController : ControllerBase
{
    private readonly StripeService _stripe;

    public PaymentController(StripeService stripe)
    {
        _stripe = stripe;
    }

    [HttpPost("intent")]
    [Authorize]
    public async Task<IActionResult> CreateIntent()
    {
        var secret = await _stripe.CreatePaymentIntent();
        return Ok(new { clientSecret = secret });
    }
}