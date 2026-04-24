using neneticket_backend.Data;
using neneticket_backend.Models;
using Microsoft.EntityFrameworkCore;

public class ShowtimeRepository : IShowtimeRepository
{
    private readonly ApplicationDbContext _context;

    public ShowtimeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Showtime>> GetAllAsync()
    {
        return await _context.Showtimes
            .Include(s => s.Movie)
            .Include(s => s.Room)
                .ThenInclude(r => r.Seats) 
            .ToListAsync();
    }

    public async Task<Showtime?> GetByIdAsync(int id)
    {
        return await _context.Showtimes
            .Include(s => s.Movie)
            .Include(s => s.Room)
                .ThenInclude(r => r.Seats) 
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task AddAsync(Showtime showtime)
    {
        await _context.Showtimes.AddAsync(showtime);
    }

    public void Update(Showtime showtime)
    {
        _context.Showtimes.Update(showtime);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}