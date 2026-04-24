using neneticket_backend.Models;

public interface IShowtimeRepository
{
    Task<IEnumerable<Showtime>> GetAllAsync();
    Task<Showtime?> GetByIdAsync(int id);
    Task AddAsync(Showtime showtime);
    void Update(Showtime showtime);
    Task<bool> SaveChangesAsync();
}