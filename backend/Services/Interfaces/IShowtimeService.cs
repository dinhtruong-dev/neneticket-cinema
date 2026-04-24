using neneticket_backend.DTO.Seats;
using neneticket_backend.DTO.Showtimes;
using neneticket_backend.Models;

public interface IShowtimeService
{
    Task<IEnumerable<ShowtimeDto>> GetAllAsync();
    Task<ShowtimeDto?> GetByIdAsync(int id);
    Task<ShowtimeDto> CreateAsync(CreateShowtimeDto dto);
    Task<bool> DeactivateAsync(int id);
    Task<bool> UpdateAsync(int id, UpdateShowtimeDto dto);
    Task<List<SeatStatusDto>> GetSeatsStatusAsync(int showtimeId);
    Task<IEnumerable<ShowtimeDto>> GetActiveShowtimesAsync();
    Task<bool> ActivateAsync(int id);
    Task<bool> DeleteAsync(int id);
}