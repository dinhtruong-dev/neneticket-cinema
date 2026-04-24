using neneticket_backend.DTO.CinemasBrand;
using neneticket_backend.Repositories.Interfaces;
using neneticket_backend.Services.Interfaces;


namespace neneticket_backend.Services.Implementations
{
    public class CinemaBranchService : ICinemaBranchService
    {
        private readonly ICinemaBranchRepository _repo;

        public CinemaBranchService(ICinemaBranchRepository repo)
        {
            _repo = repo;
        }

        private CinemaBranchDto Map(CinemaBranch b) => new CinemaBranchDto
        {
            Id = b.Id,
            CinemaId = b.CinemaId,
            CinemaName = b.Cinema?.Name ?? "",
            Name = b.Name,
            Address = b.Address,
            City = b.City,
            IsActive = b.IsActive
        };

        public async Task<IEnumerable<CinemaBranchDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();
            return data.Select(Map);
        }

        public async Task<CinemaBranchDto?> GetByIdAsync(int id)
        {
            var b = await _repo.GetByIdAsync(id);
            return b != null ? Map(b) : null;
        }

        public async Task<IEnumerable<CinemaBranchDto>> GetByCinemaIdAsync(int cinemaId)
        {
            var data = await _repo.GetByCinemaIdAsync(cinemaId);
            return data.Select(Map);
        }

        public async Task<CinemaBranchDto> CreateAsync(CreateCinemaBranchDto dto)
        {
            var branch = new CinemaBranch
            {
                CinemaId = dto.CinemaId,
                Name = dto.Name,
                Address = dto.Address,
                City = dto.City,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            await _repo.AddAsync(branch);
            await _repo.SaveChangesAsync();

            return Map(branch);
        }

        public async Task<bool> UpdateAsync(int id, UpdateCinemaBranchDto dto)
        {
            var branch = await _repo.GetByIdAsync(id);
            if (branch == null) return false;

            branch.Name = dto.Name;
            branch.Address = dto.Address;
            branch.City = dto.City;
            branch.UpdatedAt = DateTime.Now;

            _repo.Update(branch);
            return await _repo.SaveChangesAsync();
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var branch = await _repo.GetByIdAsync(id);
            if (branch == null) return false;

            branch.IsActive = false;
            branch.UpdatedAt = DateTime.Now;

            _repo.Update(branch);
            return await _repo.SaveChangesAsync();
        }

        public async Task<bool> ActivateAsync(int id)
        {
            var branch = await _repo.GetByIdAsync(id);
            if (branch == null) return false;

            branch.IsActive = true;
            branch.UpdatedAt = DateTime.Now;

            _repo.Update(branch);
            return await _repo.SaveChangesAsync();
        }
    }
}
