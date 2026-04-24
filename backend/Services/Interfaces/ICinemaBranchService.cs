using neneticket_backend.DTO.CinemasBrand;

namespace neneticket_backend.Services.Interfaces
{
    public interface ICinemaBranchService
    {
        Task<IEnumerable<CinemaBranchDto>> GetAllAsync();
        Task<CinemaBranchDto?> GetByIdAsync(int id);
        Task<IEnumerable<CinemaBranchDto>> GetByCinemaIdAsync(int cinemaId);

        Task<CinemaBranchDto> CreateAsync(CreateCinemaBranchDto dto);
        Task<bool> UpdateAsync(int id, UpdateCinemaBranchDto dto);

        Task<bool> DeactivateAsync(int id);
        Task<bool> ActivateAsync(int id);
    }
}
