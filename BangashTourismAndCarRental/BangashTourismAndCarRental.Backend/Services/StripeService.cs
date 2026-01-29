using Stripe;

namespace BangashRentACar.Backend.Services;

public class StripeService
{
    public async Task<string> CreatePaymentIntent()
    {
        var options = new PaymentIntentCreateOptions
        {
            Amount = 10000,
            Currency = "usd"
        };

        var service = new PaymentIntentService();
        var intent = await service.CreateAsync(options);

        return intent.ClientSecret;
    }
}