using neneticket_backend.Data;
using neneticket_backend.Models;
using Microsoft.EntityFrameworkCore;

public class CinemaRepository : ICinemaRepository
{
    private readonly ApplicationDbContext _context;

    public CinemaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Cinema>> GetAllAsync()
    {
        return await _context.Cinemas
            .Include(c => c.Branches)
                .ThenInclude(b => b.Rooms)
            .ToListAsync();
    }

    public async Task<Cinema?> GetByIdAsync(int id)
    {
        return await _context.Cinemas
            .Include(c => c.Branches)
                .ThenInclude(b => b.Rooms)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AddAsync(Cinema cinema)
    {
        await _context.Cinemas.AddAsync(cinema);
    }

    public void Update(Cinema cinema)
    {
        _context.Cinemas.Update(cinema);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}