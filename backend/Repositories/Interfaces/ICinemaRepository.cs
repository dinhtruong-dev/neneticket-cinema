using neneticket_backend.Models;

public interface ICinemaRepository
{
    Task<IEnumerable<Cinema>> GetAllAsync();
    Task<Cinema?> GetByIdAsync(int id);
    Task AddAsync(Cinema cinema);
    void Update(Cinema cinema);
    Task<bool> SaveChangesAsync();
}