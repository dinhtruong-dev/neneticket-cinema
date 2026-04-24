using neneticket_backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace neneticket_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }
 
     
        [HttpGet("booking/{bookingId}")]
        public async Task<IActionResult> GetByBooking(int bookingId)
        {
            var tickets = await _ticketService.GetByBookingId(bookingId);

            return Ok(new
            {
                data = tickets
            });
        }

        [HttpGet("check")]
        public async Task<IActionResult> CheckSeat(int showtimeId, int seatId)
        {
            var isAvailable = await _ticketService.IsSeatAvailable(showtimeId, seatId);

            return Ok(new
            {
                showtimeId,
                seatId,
                isAvailable
            });
        }
    }
}