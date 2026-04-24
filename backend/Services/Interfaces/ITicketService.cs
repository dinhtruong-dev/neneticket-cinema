using neneticket_backend.Models;

namespace neneticket_backend.Services.Interfaces
{
    public interface ITicketService
    {
        Task<string> HoldSeat(int bookingId, int showtimeId, int seatId, decimal price);

        Task<string> ConfirmPayment(int bookingId);

        Task<List<Ticket>> GetByBookingId(int bookingId);

        Task<bool> IsSeatAvailable(int showtimeId, int seatId);

        Task<string> ReleaseSeat(int bookingId);
    }
}