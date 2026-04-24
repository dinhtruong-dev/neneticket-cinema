using neneticket_backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace neneticket_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public PaymentController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet("payos-return")]
        public async Task<IActionResult> PayOSReturn(
            [FromQuery] int bookingId,
            [FromQuery] string code,
            [FromQuery] string id,
            [FromQuery] bool cancel,
            [FromQuery] string status,
            [FromQuery] long orderCode)
        {
            string frontendUrl = "http://localhost:5173/home";

            var booking = await _bookingService.GetByIdAsync(bookingId);
            if (booking == null) return Redirect($"{frontendUrl}?paymentStatus=error");
            string bCode = booking?.BookingCode ?? "unknown";

            if (cancel)
            {
                await _bookingService.CancelPaymentAsync(bookingId);
                return Redirect($"{frontendUrl}?paymentStatus=cancelled&bookingCode={bCode}");
            }

            if (status == "PAID" || code == "00")
            {
                await _bookingService.ConfirmPaymentAsync(bookingId, orderCode.ToString());
                return Redirect($"{frontendUrl}?paymentStatus=success&bookingCode={bCode}");
            }

            await _bookingService.CancelPaymentAsync(bookingId);
            return Redirect($"{frontendUrl}?paymentStatus=failed&bookingCode={bCode}");
        }

        [HttpGet("payos-cancel")]
        public async Task<IActionResult> PayOSCancel([FromQuery] int bookingId)
        {
            await _bookingService.CancelPaymentAsync(bookingId);

            string frontendUrl = "http://localhost:5173/home";
            return Redirect($"{frontendUrl}?paymentStatus=cancelled&bookingId={bookingId}");
        }
    }
}