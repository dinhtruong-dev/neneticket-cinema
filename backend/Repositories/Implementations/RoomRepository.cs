using neneticket_backend.Data;
using neneticket_backend.Models;
using neneticket_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace neneticket_backend.Repositories.Implementations
{
    public class RoomRepository : IRoomRepository
    {
        private readonly ApplicationDbContext _context;

        public RoomRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Room>> GetAllAsync()
        {
            return await _context.Rooms
                .Include(r => r.CinemaBranch)
                    .ThenInclude(b => b.Cinema)
                .Include(r => r.Seats)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Room>> GetByCinemaBranchIdAsync(int branchId)
        {
            return await _context.Rooms
                .Where(r => r.CinemaBranchId == branchId)
                .Include(r => r.CinemaBranch)
                    .ThenInclude(b => b.Cinema)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Room?> GetByIdAsync(int id)
        {
            return await _context.Rooms
                .Include(r => r.CinemaBranch)
                    .ThenInclude(b => b.Cinema)
                .Include(r => r.Seats)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task AddAsync(Room room)
        {
            await _context.Rooms.AddAsync(room);
        }

        public void Update(Room room)
        {
            _context.Rooms.Update(room);
        }

        public void Delete(Room room)
        {
            _context.Rooms.Remove(room);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}