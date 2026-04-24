using neneticket_backend.Models;

namespace neneticket_backend.Repositories.Interfaces
{
    public interface IRoomRepository
    {
        Task<IEnumerable<Room>> GetAllAsync();
        Task<IEnumerable<Room>> GetByCinemaBranchIdAsync(int branchId);
        Task<Room?> GetByIdAsync(int id);
        Task AddAsync(Room room);
        void Update(Room room);
        void Delete(Room room);
        Task<bool> SaveChangesAsync();
    }
}