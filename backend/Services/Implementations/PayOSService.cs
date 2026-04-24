using neneticket_backend.Models;
using neneticket_backend.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using PayOS;
using PayOS.Models;
using PayOS.Models.V2.PaymentRequests;

namespace neneticket_backend.Services.Implementations
{
    public class PayOSService : IPayOSService
    {
        private readonly IConfiguration _config;
        private readonly PayOSClient _payOS; 

        public PayOSService(IConfiguration config)
        {
            _config = config;
            _payOS = new PayOSClient(
                _config["PayOS:ClientId"],
                _config["PayOS:ApiKey"],
                _config["PayOS:ChecksumKey"]
            );
        }

        public async Task<string> CreatePaymentUrl(Booking booking)
        {
            string returnUrl = $"{_config["PayOS:ReturnUrl"]}?bookingId={booking.Id}";
            string cancelUrl = $"{_config["PayOS:CancelUrl"]}?bookingId={booking.Id}";

            long orderCode = long.Parse(DateTimeOffset.UtcNow.ToString("yyMMddHHmm") + booking.Id.ToString());

            var paymentRequest = new CreatePaymentLinkRequest
            {
                OrderCode = orderCode,
                Amount = (int)booking.TotalAmount,
                Description = $"Thanh toan don {booking.Id}",
                CancelUrl = cancelUrl,
                ReturnUrl = returnUrl
            };

            var paymentLink = await _payOS.PaymentRequests.CreateAsync(paymentRequest);

            return paymentLink.CheckoutUrl;
        }
    }
}