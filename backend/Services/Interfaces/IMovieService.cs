using neneticket_backend.DTO.Movies;
using neneticket_backend.Models;

public interface IMovieService
{
    Task<IEnumerable<MovieDto>> GetMoviesAsync(string? search);
    Task<MovieDto?> GetMovieDetailAsync(int id);
    Task<MovieDto> CreateMovieAsync(CreateMovieDto dto);
    Task<bool> RemoveMovieAsync(int id);
    Task<bool> UpdateMovieAsync(int id, UpdateMovieDto dto);
    Task<IEnumerable<MovieDto>> GetHotMoviesAsync();
}