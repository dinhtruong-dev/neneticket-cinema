using neneticket_backend.Models;

namespace neneticket_backend.Repositories.Interfaces
{
    public interface IMovieRepository
    {
        Task<IEnumerable<Movie>> GetAllAsync(string? search);
        Task<Movie?> GetByIdAsync(int id);
        Task AddAsync(Movie movie);
        void Update(Movie movie);
        void Delete(Movie movie);
        Task<bool> SaveChangesAsync();
        Task<IEnumerable<Movie>> GetHotMoviesAsync(int count);
        Task<bool> HasAnyBookingsAsync(int movieId);

    }
}
