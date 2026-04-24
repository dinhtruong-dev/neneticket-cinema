using neneticket_backend.Data;
using neneticket_backend.Models;
using neneticket_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace neneticket_backend.Repositories.Implementations
{
    public class TicketRepository : ITicketRepository
    {
        private readonly ApplicationDbContext _context;

        public TicketRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsSeatBooked(int showtimeId, int seatId)
        {
            return await _context.Tickets.AnyAsync(t =>
                t.ShowtimeId == showtimeId &&
                t.SeatId == seatId &&
                (t.Status == "Holding" || t.Status == "Booked")
            );
        }
        public async Task AddAsync(Ticket ticket)
        {
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Ticket>> GetTicketsByBookingId(int bookingId)
        {
            return await _context.Tickets
                .Include(t => t.Seat)
                .Where(t => t.BookingId == bookingId)
                .ToListAsync();
        }
    }
}