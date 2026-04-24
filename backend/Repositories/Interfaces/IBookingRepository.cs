using neneticket_backend.Models;

public interface IBookingRepository
{
    Task<IEnumerable<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task AddAsync(Booking booking);
    void Update(Booking booking);
    Task<bool> SaveChangesAsync();
}