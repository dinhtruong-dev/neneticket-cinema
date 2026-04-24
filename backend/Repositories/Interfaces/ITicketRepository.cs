namespace neneticket_backend.Repositories.Interfaces
{
    public interface ITicketRepository
    {
        Task<bool> IsSeatBooked(int showtimeId, int seatId);
        Task AddAsync(Ticket ticket);
        Task<List<Ticket>> GetTicketsByBookingId(int bookingId);
    }
}
