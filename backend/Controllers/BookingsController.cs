using neneticket_backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QRCoder;
using System.Security.Claims;


namespace neneticket_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IPayOSService _payOSService;
        private readonly IEmailService _emailService;

        public BookingsController(
            IBookingService bookingService,
            IPayOSService payOSService,
            IEmailService emailService)
        {
            _bookingService = bookingService;
            _payOSService = payOSService;
            _emailService = emailService;
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetBooking(int id)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId)) return Unauthorized();

                var bookingDetail = await _bookingService.GetBookingDetailsAsync(id, userId);

                return Ok(new { message = "Lấy thông tin thành công", data = bookingDetail });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreateBookingDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value; 
            var fullName = User.FindFirst("FullName")?.Value ?? "Khách hàng";

            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var booking = await _bookingService.CreateAsync(dto, userId);

            string movieName = booking.Showtime?.Movie?.Title ?? "Phim tại PENGU IMAX";
            string seats = string.Join(", ", booking.Tickets.Select(t => $"{t.Seat.Row}{t.Seat.Number}"));
            string total = booking.TotalAmount.ToString("N0");
            string bookingIdStr = booking.Id.ToString();

            if (dto.PaymentMethod == "PayOS" || dto.PaymentMethod == "VNPay")
            {
                var url = await _payOSService.CreatePaymentUrl(booking);
                return Ok(new { message = "Redirect PayOS", paymentUrl = url });
            }

            if (!string.IsNullOrEmpty(userEmail))
            {
                try
                {
                    await _emailService.SendBookingConfirmation(
                        userEmail,
                        fullName,
                        bookingIdStr,
                        movieName,
                        seats,
                        total
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine("LỖI GỬI MAIL: " + ex.Message);
                }
            }

            return Ok(new { message = "Cash booking success", bookingId = booking.Id });
        }
        [HttpGet("my")]
        [Authorize]
        public async Task<IActionResult> GetMyBookings()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var bookings = await _bookingService.GetByUserAsync(userId);

            return Ok(new { message = "Lấy danh sách vé thành công", data = bookings });
        }

        [HttpGet("{bookingCode}/qrcode")]
        [AllowAnonymous]
        public async Task<IActionResult> GetQRCode(string bookingCode)
        {
            try
            {
                var booking = await _bookingService.GetByBookingCodeAsync(bookingCode);
                if (booking == null)
                    return NotFound(new { message = "Không tìm thấy vé" });

                var qrContent = bookingCode;  

                using var qrGenerator = new QRCodeGenerator();
                using var qrCodeData = qrGenerator.CreateQrCode(qrContent, QRCodeGenerator.ECCLevel.Q);
                using var qrCode = new PngByteQRCode(qrCodeData);
                var qrCodeBytes = qrCode.GetGraphic(20);

                return File(qrCodeBytes, "image/png");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("check/{bookingCode}")]
        [AllowAnonymous]
        public async Task<IActionResult> CheckTicket(string bookingCode)
        {
            try
            {
                var result = await _bookingService.GetTicketCheckStatusAsync(bookingCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        [HttpPost("check/{bookingCode}")]
        public async Task<IActionResult> CheckInTicket(string bookingCode)
        {
            var result = await _bookingService.CheckInByCodeAsync(bookingCode);

            if (!result.Success)
            {
                return BadRequest(new { success = false, message = result.Message });
            }

            return Ok(new { success = true, message = result.Message });
        }
    }
}