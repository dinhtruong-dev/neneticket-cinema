namespace neneticket_backend.Repositories.Interfaces
{
    public interface ICinemaBranchRepository
    {
        Task<IEnumerable<CinemaBranch>> GetAllAsync();
        Task<CinemaBranch?> GetByIdAsync(int id);
        Task<IEnumerable<CinemaBranch>> GetByCinemaIdAsync(int cinemaId);
        Task AddAsync(CinemaBranch branch);
        void Update(CinemaBranch branch);
        Task<bool> SaveChangesAsync();
    }
}
