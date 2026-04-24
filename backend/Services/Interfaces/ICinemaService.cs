using neneticket_backend.DTO;
using neneticket_backend.DTO.Cinemas;

public interface ICinemaService
{
    Task<IEnumerable<CinemaDto>> GetAllAsync();
    Task<CinemaDto?> GetByIdAsync(int id);
    Task<CinemaDto> CreateAsync(CreateCinemaDto dto);
    Task<bool> UpdateAsync(int id, UpdateCinemaDto dto); 
    Task<bool> DeactivateAsync(int id);
}