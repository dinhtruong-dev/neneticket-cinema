using neneticket_backend.Models;
using neneticket_backend.Repositories.Interfaces;
using neneticket_backend.Services.Interfaces;

namespace neneticket_backend.Services.Implementations
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepo;

        public TicketService(ITicketRepository ticketRepo)
        {
            _ticketRepo = ticketRepo;
        }

  
        public async Task<bool> IsSeatAvailable(int showtimeId, int seatId)
        {
            var isBooked = await _ticketRepo.IsSeatBooked(showtimeId, seatId);
            return !isBooked;
        }

        public async Task<string> HoldSeat(int bookingId, int showtimeId, int seatId, decimal price)
        {
            var isBooked = await _ticketRepo.IsSeatBooked(showtimeId, seatId);

            if (isBooked)
                return "Ghế đã được đặt!";

            var ticket = new Ticket
            {
                BookingId = bookingId,
                ShowtimeId = showtimeId,
                SeatId = seatId,
                Price = price,
                Status = "Holding",
                HoldExpiredAt = DateTime.UtcNow.AddMinutes(5)
            };

            await _ticketRepo.AddAsync(ticket);

            return "OK";
        }

        public async Task<string> ConfirmPayment(int bookingId)
        {
            var tickets = await _ticketRepo.GetTicketsByBookingId(bookingId);

            if (tickets == null || !tickets.Any())
                return "Không có vé";

            foreach (var t in tickets)
            {
                // hết hạn giữ ghế
                if (t.HoldExpiredAt < DateTime.UtcNow)
                {
                    t.Status = "Expired";
                    continue;
                }

                t.Status = "Booked";
            }

            return "OK";
        }


        public async Task<List<Ticket>> GetByBookingId(int bookingId)
        {
            return await _ticketRepo.GetTicketsByBookingId(bookingId);
        }

        public async Task<string> ReleaseSeat(int bookingId)
        {
            var tickets = await _ticketRepo.GetTicketsByBookingId(bookingId);

            if (tickets == null || !tickets.Any())
                return "Không có vé";

            foreach (var t in tickets)
            {
                if (t.Status == "Holding")
                {
                    t.Status = "Expired";
                }
            }

            return "OK";
        }
    }
}