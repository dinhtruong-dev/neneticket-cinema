using neneticket_backend.Data;
using neneticket_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace neneticket_backend.Repositories.Implementations
{
    public class CinemaBranchRepository : ICinemaBranchRepository
    {
        private readonly ApplicationDbContext _context;

        public CinemaBranchRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CinemaBranch>> GetAllAsync()
        {
            return await _context.CinemaBranches
                .Include(b => b.Cinema)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<CinemaBranch?> GetByIdAsync(int id)
        {
            return await _context.CinemaBranches
                .Include(b => b.Cinema)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<CinemaBranch>> GetByCinemaIdAsync(int cinemaId)
        {
            return await _context.CinemaBranches
                .Where(b => b.CinemaId == cinemaId)
                .Include(b => b.Cinema)
                .ToListAsync();
        }

        public async Task AddAsync(CinemaBranch branch)
        {
            await _context.CinemaBranches.AddAsync(branch);
        }

        public void Update(CinemaBranch branch)
        {
            _context.CinemaBranches.Update(branch);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
